"""Pure text synchronization of the accepted West seam candidate into its guarded producer."""
def adapt(text):
    if '// West R2 upper wood seam' in text:return text
    text=text.replace('new Vector2(206.9f,168.66f)','new Vector2(206.9f,168.69f)').replace('(206.9,168.66)','(206.9,168.69)')
    needle='                var content=Components<WindwardRoomContent>(scene).Single();'
    patch='''                // West R2 upper wood seam: only these new copied support colliders.
                if(index==11)foreach(string id in new[]{"forest/1658144489/tilemap-4419733978505663982/spawn--18,38,0","forest/1658144489/tilemap-4419733978505663982/spawn--17,38,0"}){
                    var support=scene.GetRootGameObjects().Single(g=>g.name==id).GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();
                    float top=support.bounds.max.y;if(Mathf.Abs(top-167.75f)<.0001f)support.offset+=Vector2.up*.03f;
                    else if(Mathf.Abs(top-167.78f)>.0001f)throw new InvalidOperationException("Unexpected upper wood support source");
                }
'''
    if needle not in text:raise RuntimeError('Producer sync target missing')
    text=text.replace(needle,patch+needle)
    text=text.replace('原底口/右口/地图/检查点/跟随镜头保持；新往返', '原底口/右口/地图/检查点/跟随镜头保持；两原上口木支撑BoxCollider.offset.y+0.03(顶167.75到167.78)，根位置/Prefab/单向关系不动；新往返')
    return text
