using System;
using System.Collections;
using System.Collections.Generic;
using TetrisServer;
using TetrisServer.Models;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TetrisOtherPlayerViewClient : MonoBehaviour
{
    public static TetrisOtherPlayerViewClient Get { get; private set; }
    private TetrisClient _client;
    [SerializeField]
    private Tilemap _tilemap;
    [SerializeField]
    private Dictionary<string, Tilemap> _tilemaps;
    [SerializeField]
    private Tile _tile;

    void Awake()
    {
        Get = this;
        _tilemap.gameObject.SetActive(false);
        _tilemaps = new();
        StartCoroutine(Connect());
    }

    IEnumerator Connect()
    {
        _client = new();
        _client.OnMapUpdate += OnMapUpdate;
        var task = _client.ConnectAsync("pear-tree.iptime.org", 8080);

        yield return new WaitUntil(() => task.IsCompleted);

        Debug.Log($"내 ID: {_client.MyPlayerId}");
    }

    private void OnDestroy()
    {
        _client.Disconnect();
    }

    public async void SendMap(bool[,] map)
    {
        if (map == null)
        {
            Debug.LogWarning("SendMap called with null map.");
            return;
        }

        var width = map.GetLength(0);
        var height = map.GetLength(1);
        var maxWidth = Mathf.Min(width, MapUpdateMessage.mapWidth);
        var maxHeight = Mathf.Min(height, MapUpdateMessage.mapHeight);

        var maps = new bool[MapUpdateMessage.size];
        for (var i = 0; i < maxHeight; i++)
        {
            for (var j = 0; j < maxWidth; j++)
            {
                maps[j + i * MapUpdateMessage.mapWidth] = map[j, i];
            }
        }

        await _client.SendMyMapAsync(maps);
    }

    private void Update()
    {
        _client.Update();
    }

    private void OnMapUpdate(MapUpdateMessage message)
    {
        if (_tilemaps.TryGetValue(message.PlayerId, out var tilemap) == false)
        {
            tilemap = Instantiate(_tilemap, new(_tilemaps.Count * 12, 0, 0), Quaternion.identity, transform);
            tilemap.gameObject.SetActive(true);
            _tilemaps[message.PlayerId] = tilemap;
        }

        var map = message.Map;
        for (var i = 0; i < MapUpdateMessage.mapHeight; i++)
        {
            for (var j = 0; j < MapUpdateMessage.mapWidth; j++)
            {
                tilemap.SetTile(new(j, i, 0), map[j + i * MapUpdateMessage.mapWidth] ? _tile : null);
            }
        }
    }
}