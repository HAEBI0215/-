using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TetrisServer.Models;
using UnityEngine;

namespace TetrisServer
{
	public class TetrisClient
	{
		private TcpClient _client;
		private StreamReader _reader;
		private StreamWriter _writer;

		public string MyPlayerId { get; private set; }
		public event Action<MapUpdateMessage> OnMapUpdate;

		public async Task<bool> ConnectAsync(string serverIp = "127.0.0.1", int port = 8080)
		{
			try
			{
				_client = new TcpClient();
				await _client.ConnectAsync(serverIp, port);

				var stream = _client.GetStream();
				_reader = new StreamReader(stream, Encoding.UTF8);
				_writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

				var welcomeLine = await _reader.ReadLineAsync();
				if (welcomeLine != null)
				{
					welcomeLine = welcomeLine.TrimStart('\uFEFF');
					var welcome = JsonConvert.DeserializeObject<WelcomeMessage>(welcomeLine);
					MyPlayerId = welcome?.PlayerId;
					Debug.Log($"[클라] 서버 연결 성공! 내 ID: {MyPlayerId}");
				}

				_ = Task.Run(ReceiveLoop);

				return true;
			}
			catch (Exception ex)
			{
				Debug.Log($"[클라 에러] 연결 실패: {ex.Message}");
				return false;
			}
		}

		public async Task SendMyMapAsync(bool[] myMap)
		{
			if (_writer == null)
			{
				Debug.Log("[클라 에러] 서버에 연결되지 않았습니다");
				return;
			}

			try
			{
				var message = new MapUpdateMessage
				{
					PlayerId = MyPlayerId ?? "Unknown",
					Map = myMap
				};

				var json = JsonConvert.SerializeObject(message);
				await _writer.WriteLineAsync(json);

				Debug.Log($"[클라] 내 맵 전송 완료");
			}
			catch (Exception ex)
			{
				Debug.Log($"[클라 에러] 맵 전송 실패: {ex.Message}");
			}
		}

		private async Task ReceiveLoop()
		{
			try
			{
				while (_reader != null)
				{
					var line = await _reader.ReadLineAsync();

					if (line == null)
						break;

					// BOM 문자 제거
					line = line.TrimStart('\uFEFF');
 
					if (string.IsNullOrWhiteSpace(line))
						continue;

					var message = JsonConvert.DeserializeObject<MapUpdateMessage>(line);

					if (message != null)
					{
						Debug.Log($"[클라] {message.PlayerId}의 맵 업데이트 수신");
						_mapUpdateMessages.Enqueue(message);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Log($"[클라 에러] 수신 중단: {ex.Message}");
			}
		}

		public void Disconnect()
		{
			_reader?.Dispose();
			_writer?.Dispose();
			_client?.Dispose();

			Debug.Log("[클라] 연결 종료");
		}

		private readonly Queue<MapUpdateMessage> _mapUpdateMessages = new();

		public void Update()
		{
			while (_mapUpdateMessages.TryDequeue(out var message))
			{
				OnMapUpdate?.Invoke(message);
			}
		}
	}
}