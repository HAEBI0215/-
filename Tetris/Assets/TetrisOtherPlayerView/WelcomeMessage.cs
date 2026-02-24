namespace TetrisServer.Models
{
	/// <summary>
	/// 서버가 클라이언트 연결 시 보내는 환영 메시지
	/// </summary>
	public class WelcomeMessage
	{
		/// <summary>
		/// 메시지 타입 (항상 "Welcome")
		/// </summary>
		public string Type { get; set; } = "Welcome";

		/// <summary>
		/// 서버가 할당한 플레이어 ID
		/// </summary>
		public string PlayerId { get; set; } = string.Empty;
	}
}