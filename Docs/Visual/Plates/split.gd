extends SceneTree
# Rebuild using Godot --headless --script .../split.gd from the Plates directory.
func _initialize():
    var src=Image.load_from_file("master.png")
    var fill=Image.load_from_file("fill.png")
    var dir="../../../Game/Art/Relief/"
    var rects={
        "sky":Rect2i(0,75,1594,588),"sea":Rect2i(0,663,1594,248),
        "ship":Rect2i(52,353,561,449),"oracle":Rect2i(825,126,769,635),
        "surf":Rect2i(0,666,1594,245),"border":Rect2i(0,39,1594,35),
        "amphora":Rect2i(839,478,56,142),"wreath":Rect2i(904,467,79,157)}
    var native=fill.duplicate()
    native.resize(1594,987,Image.INTERPOLATE_NEAREST)
    var foreground=Image.create_empty(1594,245,false,Image.FORMAT_RGBA8)
    var layers={}
    for key in rects:
        layers[key]=Image.create_empty(rects[key].size.x,rects[key].size.y,false,Image.FORMAT_RGBA8)
    var line=[760,775,784,790,802,791,778,770,775,790,795,793,786,750,709,734,761,768,775,780,778,758,759,776,777,760,746,736,723,725,733,744,752,737,728,711,694,685,679,677,675]
    var face=PackedVector2Array([Vector2(1239,291),Vector2(1250,271),Vector2(1366,258),Vector2(1395,393),Vector2(1327,462),Vector2(1310,456),Vector2(1295,428),Vector2(1260,398)])
    var gap=PackedVector2Array([Vector2(1130,365),Vector2(1240,370),Vector2(1260,407),Vector2(1290,436),Vector2(1320,463),Vector2(1355,440),Vector2(1383,496),Vector2(1375,512),Vector2(1306,555),Vector2(1244,544),Vector2(1130,483)])
    var cloth=PackedVector2Array([Vector2(1040,430),Vector2(1120,459),Vector2(1190,512),Vector2(1242,544),Vector2(1298,564),Vector2(1338,554),Vector2(1370,526),Vector2(1388,479),Vector2(1376,432),Vector2(1290,309),Vector2(1350,193),Vector2(1408,191),Vector2(1461,209),Vector2(1515,279),Vector2(1594,362),Vector2(1594,666),Vector2(1490,703),Vector2(1380,728),Vector2(1270,747),Vector2(1110,725),Vector2(1026,726),Vector2(1064,677),Vector2(1075,500)])
    for x in 1594:
        var cut=lerpf(line[x/40],line[x/40+1],(x%40)/40.)
        for y in range(75,911):
            var pos=Vector2i(x,y)
            var c=src.get_pixel(x,y)
            var base=fill.get_pixel(mini(x,1592),y)
            var dark=c.b-c.r<0.036
            var warm=c.r>c.b
            var key=""
            if rects.ship.has_point(pos) and (warm or dark and c.b<.085):
                key="ship"
            if rects.oracle.has_point(pos):
                if x<1130 and y>400 and y<664:
                    if warm or dark and c.b<.085:
                        key="oracle"
                elif x>=1130:
                    if y<480 and x>1190 and (c.r<.62 and c.b<.19 or x>=1240 and x<1386 and y>=270 and y<460 and c.b>.39 and c.g>.51):
                        if dark:key="oracle"
                    if y>=420 and (dark and c.b<.16 or warm and base.r<.6):
                        key="oracle"
                    if x>=1248 and x<1380 and y>=286 and y<455 and c.r>.65 and c.b>.395:
                        key="oracle"
                if y>655 and (c.b>c.r+.02 or c.b>.32):key=""
                if key=="oracle" and x<1190 and y<405:key=""
                if key=="oracle" and rects.amphora.has_point(pos):key="amphora"
                if key=="oracle" and rects.wreath.has_point(pos):key="wreath"
            if key=="ship" and ((y<410 and abs(x-276)>(y-360)*1.3+15) or (x<102 and y<530) or (x>449 and y<550) or (x>534 and y<608)):key=""
            if x>1190 and y<526:
                if Geometry2D.is_point_in_polygon(pos,face):key="oracle"
                elif key=="oracle" and (y<138 or (x<1230 and y>265) or (y<245 and x>1460) or (y<200 and x>1400) or (x>=1500 and y<289) or (x<1260 and y>350) or (c.r>.3 and abs(c.r-base.r)<.17 and y<400 and x<1530)):key=""
            if x>=1130 and y>365 and y<555 and Geometry2D.is_point_in_polygon(pos,gap):key=""
            if x>1150 and y>550 and y<708 and (c.b<.113 or warm):key="oracle"
            if x>=960 and y>=666 and y<=743 and warm:key="oracle"
            if x>=52 and x<613 and y>705 and y<801 and (warm or c.b<.08):key="ship"
            if x>1000 and y>180 and y<751 and Geometry2D.is_point_in_polygon(pos,cloth):key="oracle"
            if x>1100 and x<1220 and y<299:key=""
            if x>1190 and y<158 and x<1290:key=""
            if x>1300 and y>=700 and c.b>.26:key=""
            if x>900 and y>666 and y<744 and c.b>.3:key=""
            if x>1380 and x<1512 and y>=190 and y<310 and c.r<.55 and c.b<.2:key="oracle"
            if x>=1220 and x<=1400 and y>=192 and y<=410 and c.r<.5 and c.b<.17:key="oracle"
            if x>1300 and y>450 and y<497 and c.r<.2 and x<1352:key=""
            if key!="" and not rects[key].has_point(pos):key=""
            if y>=cut and y>=666 and (key=="" or y>800):key="surf"
            if key=="ship" and y>680 and c.b>.33 and not warm:key=""
            if key=="":native.set_pixel(x,y,c)
            if key=="surf":foreground.set_pixel(x,y-666,c)
            var back="sky" if y<663 else "sea"
            layers[back].set_pixelv(pos-rects[back].position,base)
            if y>=666 and y>=cut:
                layers.surf.set_pixel(x,y-666,base)
                if key=="surf":continue
            if key!="":
                layers[key].set_pixelv(pos-rects[key].position,c)
    var original={
        "sky":native.get_region(rects.sky),"sea":native.get_region(rects.sea),
        "surf":foreground,"top":src.get_region(Rect2i(0,0,1594,75)),
        "bottom":src.get_region(Rect2i(0,911,1594,76))}
    rects.top=Rect2i(0,0,1594,75)
    rects.bottom=Rect2i(0,911,1594,76)
    var combined=Image.create_empty(1594,987,false,Image.FORMAT_RGBA8)
    var layout={}
    for key in ["sky","sea","top","bottom","ship","oracle","amphora","wreath","surf"]:
        var img=original[key] if key in original else layers[key]
        var origin=rects[key].position
        layout[key]=[origin.x,origin.y]
        img.convert(Image.FORMAT_RGBA8)
        img.save_png("native/"+key+".png")
        combined.blend_rect(img,Rect2i(Vector2i.ZERO,img.get_size()),origin)
    var manifest=FileAccess.open("native/layout.json",FileAccess.WRITE)
    manifest.store_string(JSON.stringify(layout,"  ",false))
    src.convert(Image.FORMAT_RGBA8)
    print("MATCH ",combined.get_data()==src.get_data())
    # Keep original glaze where actors never occlude it. Extend horizontally
    # with a mirrored empty sky so the moon keeps its circular silhouette.
    var sky=Image.create_empty(3050,588,false,Image.FORMAT_RGBA8)
    for x in 3050:
        for y in 588:
            var u=x-1457
            var col=fill.get_pixel(clampi(u,0,1592),y+75)
            if u<760:
                var k=abs(u)%1360
                col=fill.get_pixel(680-abs(k-680),75+y) if u<0 else src.get_pixel(u,75+270-abs(y%540-270))
                if u>=0:col=col.lerp(fill.get_pixel(u,y+75),smoothstep(0,760,u))
            if u>1592:col=fill.get_pixel(3184-u,y+75) if u<1640 else fill.get_pixel(840,y+75)
            sky.set_pixel(x,y,col)
    layers.sky=sky
    layers.border=src.get_region(rects.border)
    for key in layers:
        assert(layers[key].save_png(dir+key+".png")==OK)
    quit()



