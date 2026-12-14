using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace Ksp1StreamDeck
{
	/// <summary>
	/// Point d'entree du mod, charge au lancement du jeu et conserve entre les scenes. Diffuse la
	/// telemetrie a 10 Hz sur ws://127.0.0.1:8765 et execute les commandes recues sur le thread principal.
	/// </summary>
	[KSPAddon(KSPAddon.Startup.Instantly, true)]
	public sealed class StreamDeckMod : MonoBehaviour
	{
		// Port prefere, puis les suivants si Windows ou un autre programme refuse celui-ci (le plugin cherche dans la meme plage)
		private const int Port = 8765;
		private const int PortCount = 10;
		private const float Period = 0.1f;

		private static readonly string PortFile = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "ksp_streamdeck", "port.txt");

		private WebSocketServer _server;
		private GameBridge _bridge;
		private GameCommands _commandRunner;
		private readonly ConcurrentQueue<string> _commands = new ConcurrentQueue<string>();
		// Les messages des threads reseau sont journalises depuis le thread principal
		private readonly ConcurrentQueue<string> _logs = new ConcurrentQueue<string>();
		private float _next;
		private bool _readFailed;

		private static void Info(string message) { Debug.Log("[ksp_streamdeck] " + message); }

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			_bridge = new GameBridge(m => Debug.LogWarning("[ksp_streamdeck] " + m));
			_commandRunner = new GameCommands(Info);
			// 8765 puis ses 9 voisins, puis (port 0) un port libre choisi par Windows
			for (int i = 0; i <= PortCount; i++)
			{
				int port = i < PortCount ? Port + i : 0;
				var server = new WebSocketServer(port);
				server.Log += _logs.Enqueue;
				server.MessageReceived += _commands.Enqueue;
				try
				{
					server.Start();
					_server = server;
					Info("serveur WebSocket sur ws://127.0.0.1:" + server.Port);
					WritePortFile(server.Port);
					return;
				}
				catch (System.Exception e)
				{
					server.Dispose();
					Debug.LogWarning("[ksp_streamdeck] port " + port + " indisponible: " + e.Message);
				}
			}
			Debug.LogError("[ksp_streamdeck] aucun port disponible");
		}

		private void WritePortFile(int port)
		{
			try
			{
				System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PortFile));
				System.IO.File.WriteAllText(PortFile, port.ToString());
			}
			catch (System.Exception e) { Debug.LogWarning("[ksp_streamdeck] impossible d'ecrire " + PortFile + ": " + e.Message); }
		}

		private void Update()
		{
			if (_server == null) return;
			while (_logs.TryDequeue(out string line)) Info(line);
			while (_commands.TryDequeue(out string cmd)) _commandRunner.Execute(cmd);

			if (Time.unscaledTime < _next) return;
			_next = Time.unscaledTime + Period;
			if (_server.ClientCount == 0) return; // personne n'ecoute: on ne lit pas le jeu pour rien

			// Hors vol (ou pendant un chargement) on envoie "pas de vaisseau" (data = null)
			Dictionary<string, object> data = null;
			try { data = _bridge.ReadTelemetry(); }
			catch (System.Exception e)
			{
				if (!_readFailed) { _readFailed = true; Info("lecture de la telemetrie impossible: " + e.GetType().Name + " " + e.Message); }
			}
			_server.Broadcast(Json.Write(new Dictionary<string, object> { ["type"] = "telemetry", ["data"] = data }));
		}

		private void OnDestroy()
		{
			if (_server == null) return;
			_server.Dispose();
			_server = null;
			try { System.IO.File.Delete(PortFile); } catch { /* deja absent */ }
		}
	}
}
