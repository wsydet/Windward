using Unity.Cinemachine;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>在原有正式虚拟相机管线末端实施房间轴与取景边界，不创建新相机或身份。</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardRoomCameraPolicy : CinemachineExtension
    {
        [SerializeField] private Rect _boundary;
        [SerializeField] private Vector2Int _size=Vector2Int.one;
        [SerializeField,Min(0)] private float _smoothing=.15f;
        [SerializeField] private int _geometryVersion;
        private Transform _target;
        private Vector2 _position;
        private bool _valid;
        private bool _alignWellEntry;
        public Rect Boundary=>_boundary;
        public Vector2Int RoomSize=>_size;
        public static float FitHalfHeight(Rect boundary,float aspect)
            => Mathf.Min(WindwardRoomPuzzleStandard.ViewWidth*.5f,boundary.width*.5f,
                boundary.height*.5f*Mathf.Max(.001f,aspect))/Mathf.Max(.001f,aspect);
        public void Configure(WindwardRoomDefinition room)
        {
            _alignWellEntry = WindpathPilot.Active && room.PortGridSize == new Vector2Int(1,2) &&
                System.Array.IndexOf(room.CheckpointIds,"windpath.s8") >= 0;
            _boundary=room.ConnectionBoundary;_size=room.PortGridSize;_geometryVersion=room.PuzzleGeometryVersion;_valid=false;
            if(_geometryVersion>=4 && GetComponent<CinemachineCamera>() is { } camera)
            {
                var lens=camera.Lens;lens.OrthographicSize=WindwardRoomPuzzleStandard.ViewHeight*.5f;camera.Lens=lens;
                // v4使用新的整房范围；旧Confiner保留身份/配置但不再以旧多边形二次限制镜头。
                foreach(var confiner in camera.GetComponents<CinemachineConfiner2D>())confiner.enabled=false;
            }
        }
        public void Bind(Transform target){_target=target;_valid=false;}
        public static Vector2 Constrain(Rect boundary,Vector2Int size,Vector2 target,Vector2 halfViewport,bool alignTop=false)
        {
            float Axis(float center,float low,float high,float half,bool follows,float value)
                => !follows||high-low<=half*2?center:Mathf.Clamp(value,low+half,high-half);
            return new Vector2(Axis(boundary.center.x,boundary.xMin,boundary.xMax,halfViewport.x,size.x>1,target.x),
                Axis(alignTop&&size.y==1?Mathf.Max(boundary.center.y,boundary.yMax-halfViewport.y):boundary.center.y,boundary.yMin,boundary.yMax,halfViewport.y,size.y>1,target.y));
        }
        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,CinemachineCore.Stage stage,ref CameraState state,float deltaTime)
        {
            if(stage!=CinemachineCore.Stage.Finalize||_target==null||!state.Lens.Orthographic)return;
            var framing=WindwardRoomPuzzleStandard.LogicalBoundary(_boundary,_geometryVersion);
            if(_geometryVersion>=4){var lens=state.Lens;lens.OrthographicSize=FitHalfHeight(framing,lens.Aspect);state.Lens=lens;}
            float half=Mathf.Max(.001f,state.Lens.OrthographicSize);
            var viewport=new Vector2(half*Mathf.Max(.001f,state.Lens.Aspect),half);
            // Match the fixed S7 centre at the lower end. Preserve the well's top limit and physical seam.
            if (_alignWellEntry)
            {
                float block = WindwardRoomPuzzleStandard.BlockHeight;
                float adjacentCenter = Mathf.Max(block*.5f,block-half);
                framing.yMin += Mathf.Max(0,adjacentCenter-half);
            }
            var goal=Constrain(framing,_size,_target.position,viewport,_geometryVersion>=4);
            if(!_valid||deltaTime<0||!vcam.PreviousStateIsValid){_position=goal;_valid=true;}
            else if(deltaTime>0)_position=Vector2.Lerp(_position,goal,_smoothing<=0?1:1-Mathf.Exp(-deltaTime/_smoothing));
            // 平滑与震动都不能把最终长轴镜头带出合法取景区；短轴仍可保留原震动。
            _position=Constrain(framing,_size,_position,viewport,_geometryVersion>=4);
            state.RawPosition=new Vector3(_position.x,_position.y,state.RawPosition.z);
            var corrected=_position+(Vector2)state.PositionCorrection;
            var constrained=Constrain(framing,_size,corrected,viewport,_geometryVersion>=4);
            var correction=state.PositionCorrection;
            if(_size.x>1||_geometryVersion>=4)correction.x=constrained.x-_position.x;
            if(_size.y>1||_geometryVersion>=4)correction.y=constrained.y-_position.y;
            state.PositionCorrection=correction;
        }
    }
}
