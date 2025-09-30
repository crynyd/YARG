using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using YARG.Core.Chart;
using YARG.Core.Extensions;
using YARG.Core.Logging;
using YARG.Gameplay;
using YARG.Settings;

namespace YARG.Gameplay.Effects
{
    public partial class HonmoonController : GameplayBehaviour
    {
        private string _honmoonEffectIp;

        protected override void OnChartLoaded(SongChart chart)
        {
            YargLogger.LogDebug("[Honmoon] Initializing Honmoon controller");
            _honmoonEffectIp = SettingsManager.Settings.WledHonmoonIP.Value;
            YargLogger.LogDebug($"[Honmoon] Loaded settings: HonmoonEffect={_honmoonEffectIp}");

            if (!string.IsNullOrEmpty(_honmoonEffectIp))
            {
                SendHonmoonUpdate(250, 16);
            }
        }

        public void SendHonmoonUpdate(int palette, int speed)
        {
            YargLogger.LogDebug($"[Honmoon] Sending palette index {palette} and speed {speed}");

            if (!string.IsNullOrEmpty(_honmoonEffectIp))
            {
                StartCoroutine(UpdateHonmoonEffects(palette, speed));
            }
        }

        private IEnumerator UpdateHonmoonEffects(int palette, int speed)
        {
            var url = $"http://{_honmoonEffectIp}/json/state";
            var json = BuildHonmoonJson(palette, speed);

            using var request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (request.result != UnityWebRequest.Result.Success)
#else
            if (request.isNetworkError || request.isHttpError)
#endif
            {
                YargLogger.LogWarning($"[Honmoon] Failed to update palette ({palette}) and speed ({speed}) on {_honmoonEffectIp}: {request.error}");
            }
            else
            {
                YargLogger.LogDebug($"[Honmoon] Successfully updated palette ({palette}) and speed ({speed}) on {_honmoonEffectIp}");
            }
        }

        private string BuildHonmoonJson(int palette, int speed)
        {
            return
                $@"{{
                    ""on"": true,
                    ""bri"": 30,
                    ""transition"": 7,
                    ""ps"": -1,
                    ""pl"": -1,
                    ""AudioReactive"": {{
                        ""on"": true
                    }},
                    ""nl"": {{
                        ""on"": false,
                        ""dur"": 60,
                        ""mode"": 1,
                        ""tbri"": 0,
                        ""rem"": -1
                    }},
                    ""udpn"": {{
                        ""send"": false,
                        ""recv"": true,
                        ""sgrp"": 1,
                        ""rgrp"": 1
                    }},
                    ""lor"": 0,
                    ""mainseg"": 0,
                    ""seg"": [
                        {{
                            ""id"": 0,
                            ""start"": 0,
                            ""stop"": 60,
                            ""len"": 60,
                            ""grp"": 1,
                            ""spc"": 0,
                            ""of"": 0,
                            ""on"": true,
                            ""frz"": false,
                            ""bri"": 255,
                            ""cct"": 127,
                            ""set"": 0,
                            ""col"": [
                                [0, 0, 0],
                                [0, 0, 0],
                                [0, 0, 0]
                            ],
                            ""fx"": 109,
                            ""sx"": {speed},
                            ""ix"": 254,
                            ""pal"": {palette},
                            ""c1"": 128,
                            ""c2"": 128,
                            ""c3"": 16,
                            ""sel"": true,
                            ""rev"": false,
                            ""mi"": false,
                            ""o1"": false,
                            ""o2"": false,
                            ""o3"": false,
                            ""si"": 0,
                            ""m12"": 0
                        }}
                    ]
                }}";
        }
    }
}
