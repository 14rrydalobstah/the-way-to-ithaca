shader_type canvas_item;
render_mode unshaded;
varying vec4 tint;
void vertex(){tint=COLOR;}
void fragment(){
    // Threshold the matte before averaging. Preserve fine engraved lines under motion.
    vec2 a=dFdx(UV)*.25, b=dFdy(UV)*.25;
    vec4 c=texture(TEXTURE,UV);
    if (TEXTURE_PIXEL_SIZE.x < .0008 && TEXTURE_PIXEL_SIZE.y < .0015){
        vec4 p=texture(TEXTURE,UV-a-b), q=texture(TEXTURE,UV+a-b);
        vec4 r=texture(TEXTURE,UV-a+b), s=texture(TEXTURE,UV+a+b);
        vec4 weight=smoothstep(vec4(.84),vec4(.975),vec4(p.a,q.a,r.a,s.a));
        float sum=dot(weight,vec4(1.0));
        c.rgb=(p.rgb*weight.x+q.rgb*weight.y+r.rgb*weight.z+s.rgb*weight.w)/max(sum,.0001);
        c.a=.25*sum;
    }
    COLOR=c*tint;
}
