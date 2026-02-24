using ManageLiteAV;
using MonitorFromClient.Common;
using NamedPipe;
using NamedPipe.Messages;
using PrinterMonitor.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRTCCSharpDemo;
using TRTCCSharpDemo.Common;

namespace MonitorFromClient
{
    public partial class Form1 : Form, ITRTCCloudCallback, ITRTCAudioFrameCallback
    //, ITXDeviceObserver
    {
        private ITRTCCloud mTRTCCloud;
        private ITXDeviceManager mDeviceManager;
        private ITXLiteAVLocalRecord mLiteAVLocalRecord;
        /// <summary>
        ///  视频录制优先级
        /// </summary>
        private int priority;
        // Render mode
        // 1 for true window rendering (passed to SDK via window handle),
        // 2 for custom rendering (rendered using TXLiteAVVideoView)
        // default: 1(True window rendering)
        private int mRenderMode = 1;
        private IntPtr mCameraVideoHandle;
        private static volatile bool isRecording = false;
        private static string recordFile = string.Empty;
        private string mUserId;          // Local user Id
        private uint mRoomId;            // Room Id

        private bool mIsSetScreenSuccess;   // Whether the screen parameters are successfully set

        private List<UserVideoMeta> mMixStreamVideoMeta;   // Mixed flow information
        private List<RemoteUserInfo> mRemoteUsers;    // Remote users in the current room (except local users)
        private List<PKUserInfo> mPKUsers;  // The current Line user in the room

        // Cameras, microphones, and speaker devices currently in use
        private string mCurCameraDevice;
        private string mCurMicDevice;
        private string mCurSpeakerDevice;

        private TRTCScreenCaptureSourceInfo mScreenCaptureSourceInfo;
        // Log level: 0 indicates that the dashboard is not displayed, and 1 indicates that the dashboard is displayed
        private int mLogLevel = 0;
        // If first time to eixt
        private bool mIsFirstExitRoom;
        public bool CanRecord { get; set; }
        //private Dictionary<string, TXLiteAVVideoView> mVideoViews;
        private ManualResetEvent EndRecord = new ManualResetEvent(true);
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
            Control.CheckForIllegalCrossThreadCalls = false;
        }
        private async void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                if (!await IsMonitorActive())
                {
                    MessageBox.Show("监控程序未激活");
                    Application.Exit();
                }
                else
                {
                    ITRTCCloud trtcCloud = ITRTCCloud.getTRTCShareInstance();
                    string version = trtcCloud.getSDKVersion();
                    Debug.WriteLine(version);
                    //this.Hide();
                    //this.WindowState = FormWindowState.Minimized;
                    //this.Opacity = 0;
                    mTRTCCloud = ITRTCCloud.getTRTCShareInstance();
                    mDeviceManager = mTRTCCloud.getDeviceManager();
                    var list = mDeviceManager.getDevicesList(TXMediaDeviceType.TXMediaDeviceTypeCamera);
                    if (list.getCount() > 0)
                    {
                        var device = list.getDevicePID(list.getCount() - 1);
                        mDeviceManager.setCurrentDevice(TXMediaDeviceType.TXMediaDeviceTypeCamera, device);
                        this.CanRecord = true;
                        PipeClientConfig.Client.SendMessage(PipeNames.PrinterVideo, new RecordDeviceMessage() { DevicePId = device, CanRecord = this.CanRecord });
                    }
                    //mDeviceManager.setDeviceObserver(this);
                    mTRTCCloud.addCallback(this);
                    // Listen for a single instance event, and when the application icon is clicked, the event is returned
                    ThreadPool.RegisterWaitForSingleObject(Program.ProgramStarted, OnProgramStarted, null, -1, false);
                    //EnterRoom();
                    StartLocalRecording();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发生错误: {ex.Message}");
                Application.Exit();
            }


        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            mTRTCCloud?.stopLocalRecording();
        }

        private void OnProgramStarted(object state, bool timeout)
        {
            //// Go back to the UI thread to do this, in case the window handle has not been created yet
            //if (this.IsHandleCreated)
            //{
            //    this.BeginInvoke(new Action(() =>
            //    {
            //        if (this.IsHandleCreated)
            //        {
            //            this.Show();
            //            this.WindowState = FormWindowState.Normal; // Note:Sure to set properties after form displayed
            //            this.Activate();
            //        }
            //    }));
            //}
        }

        public void onAudioDeviceCaptureVolumeChanged(uint volume, bool muted)
        {
            Debug.WriteLine($"onAudioDeviceCaptureVolumeChanged");
        }

        public void onAudioDevicePlayoutVolumeChanged(uint volume, bool muted)
        {
            Debug.WriteLine($"onAudioDevicePlayoutVolumeChanged");

        }

        public void onAudioEffectFinished(int effectId, int code)
        {
            Debug.WriteLine($"onAudioEffectFinished");
        }

        public void onCameraDidReady()
        {
            Debug.WriteLine($"onCameraDidReady");
        }

        public void onCdnStreamStateChanged(string cdnUrl, int status, int code, string msg, nint extraInfo)
        {
            Debug.WriteLine($"onCdnStreamStateChanged");
        }

        public void onConnectionLost()
        {
            Debug.WriteLine($"onConnectionLost");
        }

        public void onConnectionRecovery()
        {
            Debug.WriteLine($"onConnectionRecovery");
        }

        public void onConnectOtherRoom(string userId, TXLiteAVError errCode, string errMsg)
        {
            Debug.WriteLine($"onConnectOtherRoom");
        }

        public void onDeviceChange(string deviceId, TXMediaDeviceType type, TRTCDeviceState state)
        {
            Debug.WriteLine($"onDeviceChange");
        }

        public void onDisconnectOtherRoom(TXLiteAVError errCode, string errMsg)
        {
            Debug.WriteLine($"onDisconnectOtherRoom{errCode}");
        }

        public void onEnterRoom(int result)
        {
            Log.I($"进入房间耗时{result}");
            Debug.WriteLine($"进入房间耗时{result}");
            if (this.IsHandleCreated)
                this.Invoke(new Action(() =>
                {
                    if (result >= 0)
                    {
                        priority = 1;
                        Log.I($"视频推送...");
                        // Successful admission
                        DataManager.GetInstance().enterRoom = true;
                        // Make sure audio and video capture inside the SDK is turned on.
                        mTRTCCloud.muteLocalVideo(TRTCVideoStreamType.TRTCVideoStreamTypeBig, false);
                        mTRTCCloud.muteLocalAudio(false);
                        //this.startLocalPreviewCheckBox.Checked = true;
                        //this.startLocalAudioCheckBox.Checked = true;
                        // Update mixed flow information
                        UpdateMixTranCodeInfo();
                        mTRTCCloud.setAudioFrameCallback(this);
                    }
                    else
                    {
                        // Entry failure
                        DataManager.GetInstance().enterRoom = false;
                        Log.I($"进房失败，请重试");
                        Debug.WriteLine("进房失败，请重试");
                    }
                }));
        }

        /// <summary>
        /// Update cloud mixing interface information
        /// (local users enter the room or remote users enter the room or open the local screen sharing screen needs to be updated)
        /// </summary>
        private void UpdateMixTranCodeInfo()
        {
            // Exit if cloud mixing function not enabled
            //if (!this.mixTransCodingCheckBox.Checked)
            //    return;
            return;
            // Exit(without mixing) if cloud mixing without auxiliary flow interface
            if (mMixStreamVideoMeta.Count == 0)
            {
                mTRTCCloud.setMixTranscodingConfig(null);
                return;
            }

            // If enter with pure audio, et each way to pure audio, and the cloud will only mix audio data
            if (DataManager.GetInstance().pureAudioStyle)
            {
                foreach (UserVideoMeta meta in mMixStreamVideoMeta)
                    meta.pureAudio = true;
            }

            // No mainstream, just stop mixing.
            //if (this.muteVideoCheckBox.Checked && this.muteAudioCheckBox.Checked)
            //{
            //    mTRTCCloud.setMixTranscodingConfig(null);
            //    return;
            //}

            // Configure the local mainstream mixed traffic information
            UserVideoMeta localMainVideo = new UserVideoMeta()
            {
                userId = mUserId
            };
            // The User after connecting the microphone can set the corresponding roomId
            foreach (UserVideoMeta info in mMixStreamVideoMeta)
            {
                foreach (PKUserInfo pKUserInfo in mPKUsers)
                {
                    if (pKUserInfo.userId.Equals(info.userId))
                    {
                        info.roomId = pKUserInfo.roomId;
                        break;
                    }
                }
            }

            // Mixed flow here only for reference. If use other display methods, please refer to the following methods
            int canvasWidth = 960, canvasHeight = 720;
            int appId = GenerateTestUserSig.APPID;
            int bizId = GenerateTestUserSig.BIZID;

            if (appId == 0 || bizId == 0)
            {
                Debug.WriteLine("混流功能不可使用，请在TRTCGetUserIDAndUserSig.h->TXCloudAccountInfo填写混流的账号信息\n");
                return;
            }
            TRTCTranscodingConfig config = new TRTCTranscodingConfig();
            config.mode = TRTCTranscodingConfigMode.TRTCTranscodingConfigMode_Manual;
            config.appId = (uint)appId;
            config.bizId = (uint)bizId;
            config.videoWidth = (uint)canvasWidth;
            config.videoHeight = (uint)canvasHeight;
            config.videoBitrate = 800;
            config.videoFramerate = 15;
            config.videoGOP = 1;
            config.audioSampleRate = 48000;
            config.audioBitrate = 64;
            config.audioChannels = 1;
            config.mixUsersArraySize = (uint)(1 + mMixStreamVideoMeta.Count);
            // Set the location information of each path subroutine (reference only)
            TRTCMixUser[] mixUsersArray = new TRTCMixUser[config.mixUsersArraySize];
            for (int i = 0; i < config.mixUsersArraySize; i++)
                mixUsersArray[i] = new TRTCMixUser();

            int zOrder = 1, index = 0;
            mixUsersArray[index].roomId = null;
            mixUsersArray[index].userId = localMainVideo.userId;
            mixUsersArray[index].pureAudio = localMainVideo.pureAudio;
            RECT rect = new RECT()
            {
                left = 0,
                top = 0,
                right = canvasWidth,
                bottom = canvasHeight
            };
            mixUsersArray[index].rect = rect;
            mixUsersArray[index].streamType = localMainVideo.streamType;
            mixUsersArray[index].zOrder = zOrder++;
            index++;
            foreach (UserVideoMeta info in mMixStreamVideoMeta)
            {
                int left = 20, top = 40;

                if (zOrder == 2)
                {
                    left = 240 / 4 * 3 + 240 * 2;
                    top = 240 / 3 * 1;
                }
                if (zOrder == 3)
                {
                    left = 240 / 4 * 3 + 240 * 2;
                    top = 240 / 3 * 2 + 240 * 1;
                }
                if (zOrder == 4)
                {
                    left = 240 / 4 * 2 + 240 * 1;
                    top = 240 / 3 * 1;
                }
                if (zOrder == 5)
                {
                    left = 240 / 4 * 2 + 240 * 1;
                    top = 240 / 3 * 2 + 240 * 1;
                }
                if (zOrder == 6)
                {
                    left = 240 / 4 * 1;
                    top = 240 / 3 * 1;
                }
                if (zOrder == 7)
                {
                    left = 240 / 4 * 1;
                    top = 240 / 3 * 2 + 240 * 1;
                }

                int right = 240 + left, bottom = 240 + top;
                if (info.roomId <= 0)
                    mixUsersArray[index].roomId = null;
                else
                    mixUsersArray[index].roomId = info.roomId.ToString();
                mixUsersArray[index].userId = info.userId;
                mixUsersArray[index].pureAudio = info.pureAudio;
                RECT rt = new RECT()
                {
                    left = left,
                    top = top,
                    right = right,
                    bottom = bottom
                };
                mixUsersArray[index].rect = rt;
                mixUsersArray[index].streamType = info.streamType;
                mixUsersArray[index].zOrder = zOrder;
                zOrder++;
                index++;
            }
            config.mixUsersArray = mixUsersArray;
            // Set cloud mixed flow configuration information
            mTRTCCloud.setMixTranscodingConfig(config);
        }
        public void onError(TXLiteAVError errCode, string errMsg, nint arg)
        {
            Debug.WriteLine($"出现异常{errCode}");

            if (errCode == TXLiteAVError.ERR_SERVER_CENTER_ANOTHER_USER_PUSH_SUB_VIDEO ||
            errCode == TXLiteAVError.ERR_SERVER_CENTER_NO_PRIVILEDGE_PUSH_SUB_VIDEO ||
            errCode == TXLiteAVError.ERR_SERVER_CENTER_INVALID_PARAMETER_SUB_VIDEO)
            {
                Debug.WriteLine("Error: 屏幕分享发起失败，是否当前已经有人发起了共享！");
            }
            else if (errCode == TXLiteAVError.ERR_MIC_START_FAIL || errCode == TXLiteAVError.ERR_CAMERA_START_FAIL ||
                errCode == TXLiteAVError.ERR_SPEAKER_START_FAIL)
            {
                Debug.WriteLine("Error: 请检查本地电脑设备。");
            }
            else
            {
                Debug.WriteLine(String.Format("SDK出错[err:{0},msg:{1}]", errCode, errMsg));
            }
        }

        public void onExitRoom(int reason)
        {

            switch (reason)
            {
                case 0:
                    Log.I("主动退出房间");
                    break;
                case 1:
                    Log.I("被服务器提出房间");
                    break;
                case 2:
                    Log.I("房间被解散");
                    break;
                default:
                    break;
            }
            mTRTCCloud.muteLocalVideo(TRTCVideoStreamType.TRTCVideoStreamTypeBig, true);
            mTRTCCloud.muteLocalAudio(true);

            DataManager.GetInstance().enterRoom = false;
            Record();
            priority = 3;
            Debug.WriteLine($"onExitRoom{reason}priority {priority}");
        }

        public void onFirstAudioFrame(string userId)
        {
            Debug.WriteLine($"onFirstAudioFrame{userId}");
        }

        public void onFirstVideoFrame(string userId, TRTCVideoStreamType streamType, int width, int height)
        {
            Debug.WriteLine($"[TRTC] onFirstVideoFrame - userId:{userId}, streamType:{streamType}, width:{width}, height:{height}");
        }

        public void onLocalRecordBegin(int errCode, string storagePath)
        {
            EndRecord.Reset();
            Debug.WriteLine($"[TRTC] onLocalRecordBegin - errCode:{errCode}, path:{storagePath}");
        }

        public void onLocalRecordComplete(int errCode, string storagePath)
        {
            Debug.WriteLine($"[TRTC] onLocalRecordComplete - errCode:{errCode}, path:{storagePath}");
            EndRecord.Set();
        }

        public void onLocalRecording(int duration, string storagePath)
        {
            Debug.WriteLine($"[TRTC] onLocalRecording - duration:{duration}ms, path:{storagePath}");
        }

        public void onMicDidReady()
        {
            Debug.WriteLine("[TRTC] onMicDidReady - Microphone is ready");
        }

        public void onMissCustomCmdMsg(string userId, int cmdId, int errCode, int missed)
        {
            Debug.WriteLine($"[TRTC] onMissCustomCmdMsg - userId:{userId}, cmdId:{cmdId}, err:{errCode}, missed:{missed}");
        }

        public void onNetworkQuality(TRTCQualityInfo localQuality, TRTCQualityInfo[] remoteQuality, uint remoteQualityCount)
        {
            //Debug.WriteLine($"[TRTC] onNetworkQuality - local:{localQuality.quality}, remoteCount:{remoteQualityCount}");
        }

        public void onPlayBGMBegin(TXLiteAVError errCode)
        {
            Debug.WriteLine($"[TRTC] onPlayBGMBegin - err:{errCode}");
        }

        public void onPlayBGMComplete(TXLiteAVError errCode)
        {
            Debug.WriteLine($"[TRTC] onPlayBGMComplete - err:{errCode}");
        }

        public void onPlayBGMProgress(uint progressMS, uint durationMS)
        {
            Debug.WriteLine($"[TRTC] onPlayBGMProgress - {progressMS}/{durationMS}ms");
        }

        public void onRecvCustomCmdMsg(string userId, int cmdID, uint seq, byte[] msg, uint msgSize)
        {
            Debug.WriteLine($"[TRTC] onRecvCustomCmdMsg - userId:{userId}, cmdId:{cmdID}, seq:{seq}, size:{msgSize}");
        }

        public void onRecvSEIMsg(string userId, byte[] message, uint msgSize)
        {
            Debug.WriteLine($"[TRTC] onRecvSEIMsg - userId:{userId}, size:{msgSize}");
        }

        public void onRemoteUserEnterRoom(string userId)
        {
            Debug.WriteLine($"[TRTC] onRemoteUserEnterRoom - userId:{userId}");
        }

        public void onRemoteUserLeaveRoom(string userId, int reason)
        {
            Debug.WriteLine($"[TRTC] onRemoteUserLeaveRoom - userId:{userId}, reason:{reason}");
        }

        public void onRemoteVideoStatusUpdated(string userId, TRTCVideoStreamType streamType, TRTCAVStatusType status, TRTCAVStatusChangeReason reason, nint extrainfo)
        {
            Debug.WriteLine($"[TRTC] onRemoteVideoStatusUpdated - userId:{userId}, stream:{streamType}, status:{status}, reason:{reason}");
        }

        public void onScreenCaptureCovered()
        {
            Debug.WriteLine("[TRTC] onScreenCaptureCovered - Screen capture covered");
        }

        public void onScreenCapturePaused(int reason)
        {
            Debug.WriteLine($"[TRTC] onScreenCapturePaused - reason:{reason}");
        }

        public void onScreenCaptureResumed(int reason)
        {
            Debug.WriteLine($"[TRTC] onScreenCaptureResumed - reason:{reason}");
        }

        public void onScreenCaptureStarted()
        {
            Debug.WriteLine("[TRTC] onScreenCaptureStarted");
        }

        public void onScreenCaptureStoped(int reason)
        {
            Debug.WriteLine($"[TRTC] onScreenCaptureStoped - reason:{reason}");
        }

        public void onSendFirstLocalAudioFrame()
        {
            Debug.WriteLine("[TRTC] onSendFirstLocalAudioFrame");
        }

        public void onSendFirstLocalVideoFrame(TRTCVideoStreamType streamType)
        {
            Debug.WriteLine($"[TRTC] onSendFirstLocalVideoFrame - streamType:{streamType}");
        }

        public void onSetMixTranscodingConfig(int errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onSetMixTranscodingConfig - err:{errCode}, msg:{errMsg}");
        }

        public void onSnapshotComplete(string userId, TRTCVideoStreamType type, byte[] data, uint length, uint width, uint height, TRTCVideoPixelFormat format)
        {
            Debug.WriteLine($"[TRTC] onSnapshotComplete - userId:{userId}, type:{type}, size:{width}x{height}, format:{format}");
        }

        public void onSpeedTest(TRTCSpeedTestResult currentResult, uint finishedCount, uint totalCount)
        {
            Debug.WriteLine($"[TRTC] onSpeedTest - progress:{finishedCount}/{totalCount}");
        }

        public void onSpeedTestResult(TRTCSpeedTestResult result)
        {
            Debug.WriteLine($"[TRTC] onSpeedTestResult - rtt:{result.rtt}ms, up:{result.upLostRate}Kbps, down:{result.downLostRate}Kbps");
        }

        public void onStartPublishCDNStream(int errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onStartPublishCDNStream - err:{errCode}, msg:{errMsg}");
        }

        public void onStartPublishing(int errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onStartPublishing - err:{errCode}, msg:{errMsg}");
        }

        public void onStartPublishMediaStream(string taskId, int code, string message, nint extraInfo)
        {
            Debug.WriteLine($"[TRTC] onStartPublishMediaStream - taskId:{taskId}, code:{code}, msg:{message}");
        }

        public void onStatistics(TRTCStatistics statis)
        {
            //Debug.WriteLine($"[TRTC] onStatistics - cpu:{statis.appCpu}%");
        }

        public void onStopPublishCDNStream(int errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onStopPublishCDNStream - err:{errCode}, msg:{errMsg}");
        }

        public void onStopPublishing(int errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onStopPublishing - err:{errCode}, msg:{errMsg}");
        }

        public void onStopPublishMediaStream(string taskId, int code, string message, nint extraInfo)
        {
            Debug.WriteLine($"[TRTC] onStopPublishMediaStream - taskId:{taskId}, code:{code}, msg:{message}");
        }

        public void onSwitchRole(TXLiteAVError errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onSwitchRole - err:{errCode}, msg:{errMsg}");
        }

        public void onSwitchRoom(TXLiteAVError errCode, string errMsg)
        {
            Debug.WriteLine($"[TRTC] onSwitchRoom - err:{errCode}, msg:{errMsg}");
        }

        public void onTestMicVolume(uint volume)
        {
            Debug.WriteLine($"[TRTC] onTestMicVolume - volume:{volume}");
        }

        public void onTestSpeakerVolume(uint volume)
        {
            Debug.WriteLine($"[TRTC] onTestSpeakerVolume - volume:{volume}");
        }

        public void onTryToReconnect()
        {
            Debug.WriteLine("[TRTC] onTryToReconnect - Attempting to reconnect...");
        }

        public void onUpdatePublishMediaStream(string taskId, int code, string message, nint extraInfo)
        {
            Debug.WriteLine($"[TRTC] onUpdatePublishMediaStream - taskId:{taskId}, code:{code}, msg:{message}");
        }

        public void onUserAudioAvailable(string userId, bool available)
        {
            Debug.WriteLine($"[TRTC] onUserAudioAvailable - userId:{userId}, available:{available}");
        }

        public void onUserEnter(string userId)
        {
            Debug.WriteLine($"[TRTC] onUserEnter - userId:{userId}");
        }

        public void onUserExit(string userId, int reason)
        {
            Debug.WriteLine($"[TRTC] onUserExit - userId:{userId}, reason:{reason}");
        }

        public void onUserSubStreamAvailable(string userId, bool available)
        {
            Debug.WriteLine($"[TRTC] onUserSubStreamAvailable - userId:{userId}, available:{available}");
        }

        public void onUserVideoAvailable(string userId, bool available)
        {
            Debug.WriteLine($"[TRTC] onUserVideoAvailable - userId:{userId}, available:{available}");
        }

        public void onUserVoiceVolume(TRTCVolumeInfo[] userVolumes, uint userVolumesCount, uint totalVolume)
        {
            Debug.WriteLine($"[TRTC] onUserVoiceVolume - userCount:{userVolumesCount}, totalVol:{totalVolume}");
        }

        public void onWarning(TXLiteAVWarning warningCode, string warningMsg, nint arg)
        {
            Debug.WriteLine($"[TRTC] onWarning - code:{warningCode}, msg:{warningMsg}");
        }




        private static async Task<bool> IsMonitorActive()
        {
            XmlConfig xmlConfig = new XmlConfig();
            var apiUrl = xmlConfig.Read("API_URL");
            var deviceSn = xmlConfig.Read("DeviceSn");
            var url = $"{apiUrl}/api/windows/isMonitorActive?sn={deviceSn}";
            var result = await HttpHelper.GetAsync<ResultVo<object>>(url);
            return result is { code: 200, success: true };
        }

        /// <summary>
        /// Users turn on the camera and microphone before entering the room and after entering the room
        /// </summary>
        /// <param name="params"></param>
        public void EnterRoom()
        {
            StopLocalRecord();
            // Determine whether a network proxy is required
            if (DataManager.GetInstance().isUseProxy)
            {
                ITXNetworkProxy networkProxy = ITXNetworkProxy.createTXNetworkProxy();
                networkProxy.setSocks5Proxy(DataManager.GetInstance().socks5ProxyIp, DataManager.GetInstance().socks5ProxyPort, "", "");
                ITXNetworkProxy.destroyTXNetworkProxy(networkProxy);
            }
            // Set the parameters required to enter the room
            TRTCParams trtcParams = new TRTCParams();
            trtcParams.sdkAppId = (uint)GenerateTestUserSig.SDKAPPID;
            //trtcParams.roomId = DataManager.GetInstance().roomId;
            trtcParams.userId = DataManager.GetInstance().userId;
            trtcParams.strRoomId = DataManager.GetInstance().strRoomId;
            trtcParams.userSig = GenerateTestUserSig.USERSIG;

            Log.I($"trtcParams.sdkAppId{trtcParams.sdkAppId} trtcParams.strRoomId {trtcParams.strRoomId} trtcParams.userId {trtcParams.userId} trtcParams.userSig {trtcParams.userSig} ");
            // If you have the rights protection requirements into the room
            // Reference document {https://cloud.tencent.com/document/product/647/32240} to complete this function.
            // Add privateMapKey obtained on the server in the following field for users who have access to the room.
            trtcParams.privateMapKey = "";
            trtcParams.businessInfo = "";
            trtcParams.role = DataManager.GetInstance().roleType;
            // If your project has audio-only bypass live broadcast requirements, please configure the parameters.
            // After this parameter is set, the audio reaches the server, and the automatic bypass starts.
            // Otherwise, if this parameter not specified,
            // the bypass discards the received audio packets before receiving the first video frame.
            if (DataManager.GetInstance().pureAudioStyle)
                trtcParams.businessInfo = "{\"Str_uc_params\":{\"pure_audio_push_mod\": 1}}";
            else
                trtcParams.businessInfo = "";

            // Customer check-in
            mTRTCCloud.enterRoom(ref trtcParams, DataManager.GetInstance().appScene);

            // If in video call mode, weak network resolution reduction is enabled by default
            if (DataManager.GetInstance().appScene == TRTCAppScene.TRTCAppSceneVideoCall)
            {
                DataManager.GetInstance().videoEncParams.enableAdjustRes = true;
            }

            // Set the default parameter Settings
            TRTCVideoEncParam encParams = new TRTCVideoEncParam();   // Video coding parameter Settings
            TRTCNetworkQosParam qosParams = DataManager.GetInstance().qosParams;      // Set network flow control paras
            mTRTCCloud.setVideoEncoderParam(ref encParams);
            mTRTCCloud.setNetworkQosParam(ref qosParams);

            TRTCRenderParams renderParams = DataManager.GetInstance().GetRenderParams();
            mTRTCCloud.setLocalRenderParams(ref renderParams);
            mTRTCCloud.setVideoEncoderMirror(DataManager.GetInstance().isRemoteVideoMirror);
            // Set beauty
            if (DataManager.GetInstance().isOpenBeauty)
                mTRTCCloud.setBeautyStyle(DataManager.GetInstance().beautyStyle, DataManager.GetInstance().beauty,
                    DataManager.GetInstance().white, DataManager.GetInstance().ruddiness);

            // Set size stream
            if (DataManager.GetInstance().pushSmallVideo)
            {
                TRTCVideoEncParam param = new TRTCVideoEncParam
                {
                    videoFps = 15,
                    videoBitrate = 100,
                    videoResolution = TRTCVideoResolution.TRTCVideoResolution_320_240
                };
                mTRTCCloud.enableSmallVideoStream(true, ref param);
            }
            // Room information
            mUserId = trtcParams.userId;
            mRoomId = trtcParams.roomId;
            string userid = trtcParams.userId;
            userid = userid.Length > 10 ? userid.Substring(0, 10) + "..." : userid;
            //this.roomLabel.Text = "房间号：" + trtcParams.roomId.ToString() + "   用户名：" + userid;
            //this.localUserLabel.Text = mUserId;

            // Whether to process only audio mode
            bool audioCallStyle = DataManager.GetInstance().pureAudioStyle;
            if (audioCallStyle)
            {
                //this.localInfoLabel.Visible = true;
                //this.localInfoLabel.Text = "纯音频模式";
                //this.muteVideoCheckBox.Checked = true;
            }
            else
            {
                //this.localInfoLabel.Text = "视频已关闭";
                //this.localInfoLabel.Visible = false;
                StartLocalVideo();
            }
            // If not the audience character enters the room, turn on the local camera to capture and preview
            if (trtcParams.role != TRTCRoleType.TRTCRoleAudience)
                mTRTCCloud.startLocalAudio(DataManager.GetInstance().AudioQuality);

            //InitLocalDevice();
            //InitLocalConfig();
        }

        private void StopLocalRecord()
        {
            // 停止视频录制
            mTRTCCloud.stopLocalRecording();

        }

        private void Record()
        {
            TRTCLocalRecordingParams param = new TRTCLocalRecordingParams();
            XmlConfig xmlConfig = new XmlConfig();
            var filePath = xmlConfig.Read("localRecordPath");
            if (string.IsNullOrEmpty(filePath))
            {
                param.filePath = SavePathUtil.GetFileName($"C:\\Temp");
            }
            else
            {
                param.filePath = SavePathUtil.GetFileName(filePath);
            }
            param.recordType = TRTCLocalRecordType.TRTCLocalRecordType_Both;
            priority = 3;
            StartLocalRecord(param);
        }


        private void StartLocalRecordingListerner()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    if (DataManager.GetInstance().enterRoom)
                    {
                        await Task.Delay(5000);
                        continue;
                    }
                    Record();
                    await Task.Delay(TimeSpan.FromHours(2));
                    mTRTCCloud.stopLocalRecording();
                }
            });
        }

        /// <summary>
        /// 本地视频录制开始
        /// </summary>
        private void StartLocalRecording()
        {

            StartLocalVideo();
            mTRTCCloud.startLocalAudio(DataManager.GetInstance().AudioQuality);
            StartLocalRecordingListerner();
        }



        private void button2_Click(object sender, EventArgs e)
        {
            mTRTCCloud.muteLocalVideo(TRTCVideoStreamType.TRTCVideoStreamTypeBig, false);
            mTRTCCloud.muteLocalAudio(false);
        }

        public void onCapturedRawAudioFrame(TRTCAudioFrame frame)
        {

        }

        public void onLocalProcessedAudioFrame(TRTCAudioFrame frame)
        {

        }

        public void onPlayAudioFrame(TRTCAudioFrame frame, string userId)
        {

        }

        public void onMixedPlayAudioFrame(TRTCAudioFrame frame)
        {

        }

        private void StartLocalVideo()
        {
            mTRTCCloud.startLocalPreview(pictureBox1.Handle);
            //mTRTCCloud.startLocalAudio(TRTCVideoStreamType.TRTCLocalStream);
            //if (mRenderMode == 2)
            //{
            //    AddCustomVideoView(this.localVideoPanel, mUserId, TRTCVideoStreamType.TRTCVideoStreamTypeBig, true);
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            mTRTCCloud.muteLocalVideo(TRTCVideoStreamType.TRTCVideoStreamTypeBig, true);
            mTRTCCloud.muteLocalAudio(true);
        }

        internal void StartPrintRecord(RecordMessage data)
        {
            if (data.Priority < this.priority)
            {
                mTRTCCloud.stopLocalRecording();
                Log.I($"关闭本地视频录制，开启打印录制 Id {data.Id} FileName{data.FileName} Priority {data.Priority}");

                TRTCLocalRecordingParams param = new TRTCLocalRecordingParams();
                XmlConfig xmlConfig = new XmlConfig();
                var filePath = xmlConfig.Read("localRecordPath");
                if (string.IsNullOrEmpty(filePath))
                {
                    param.filePath = SavePathUtil.GetFileName($"C:\\Temp", data.Id);
                }
                else
                {
                    param.filePath = SavePathUtil.GetFileName(filePath, data.Id);
                }
                param.recordType = TRTCLocalRecordType.TRTCLocalRecordType_Both;
                data.FileName = recordFile = param.filePath;
                PipeClientConfig.Client.SendMessage(PipeNames.PrinterService, data);
                this.priority = 2;
                StartLocalRecord(param);
            }
            if (data.Priority == this.priority)
            {
                data.FileName = recordFile;
                PipeClientConfig.Client.SendMessage(PipeNames.PrinterService, data);
            }
            else
            {
                Log.I($"视频通话中，打印文件视频暂不录制Id {data.Id} ");
            }
        }

        private void StartLocalRecord(TRTCLocalRecordingParams @params)
        {
            EndRecord.WaitOne();
            StartLocalVideo();
            mTRTCCloud.startLocalAudio(DataManager.GetInstance().AudioQuality);
            mTRTCCloud.startLocalRecording(ref @params);
            Debug.WriteLine($"StartLocalRecord filePath = {@params.filePath}");
        }

        internal void StopPrintRecord(RecordMessage data)
        {
            if (data.Priority == this.priority)
            {
                mTRTCCloud.stopLocalRecording();
                Log.I($"关闭打印录制，开启本地视频录制 Id {data.Id} FileName{data.FileName} Priority {data.Priority}");

                TRTCLocalRecordingParams param = new TRTCLocalRecordingParams();
                XmlConfig xmlConfig = new XmlConfig();
                var filePath = xmlConfig.Read("localRecordPath");
                if (string.IsNullOrEmpty(filePath))
                {
                    param.filePath = SavePathUtil.GetFileName($"C:\\Temp");
                }
                else
                {
                    param.filePath = SavePathUtil.GetFileName(filePath);
                }
                param.recordType = TRTCLocalRecordType.TRTCLocalRecordType_Both;
                data.FileName = recordFile = param.filePath;
                this.priority = 3;
                StartLocalRecord(param);
            }
        }



        //public void onDeviceChanged(string deviceId, TXMediaDeviceType type, TXMediaDeviceState state)
        //{
        //    // Real-time monitoring of the removal and insertion of local devices
        //    // The SDK allows you to determine whether the camera, microphone, and speaker need to be
        //    // automatically turned on or switched when the camera, microphone, and speaker are removed or inserted
        //    Log.I(String.Format("onDeviceChange : deviceId = {0}, type = {1}, state = {2}", deviceId, type, state));
        //    this.BeginInvoke(new Action(() =>
        //    {
        //        if (type == TXMediaDeviceType.TXMediaDeviceTypeCamera)
        //        {
        //            if (mVedioSettingForm != null)
        //                mVedioSettingForm.OnDeviceChange(deviceId, type, state);
        //        }
        //        else if (type == TXMediaDeviceType.TXMediaDeviceTypeMic || type == TXMediaDeviceType.TXMediaDeviceTypeSpeaker)
        //        {
        //            if (mAudioSettingForm != null)
        //                mAudioSettingForm.OnDeviceChange(deviceId, type, state);
        //        }
        //    }));
        //}

    }
}
