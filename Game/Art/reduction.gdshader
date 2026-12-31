shader_type canvas_item;
render_mode unshaded;
varying vec4 tint;
void vertex(){ tint=COLOR; }
void fragment(){
    // Sample inside the pixel footprint only on axes that are minified.
    vec2 dx=dFdx(UV), dy=dFdy(UV);
    vec2 a=dx*.265*clamp(length(dx/TEXTURE_PIXEL_SIZE)-1.,0.,1.);
    vec2 b=dy*.265*clamp(length(dy/TEXTURE_PIXEL_SIZE)-1.,0.,1.);
    vec4 s0=texture(TEXTURE,UV-a-b);
    vec4 s1=texture(TEXTURE,UV+a-b);
    vec4 s2=texture(TEXTURE,UV-a+b);
    vec4 s3=texture(TEXTURE,UV+a+b);
    float alpha=s0.a+s1.a+s2.a+s3.a;
    vec3 rgb=(s0.rgb*s0.a+s1.rgb*s1.a+s2.rgb*s2.a+s3.rgb*s3.a)/max(.0001,alpha);
    COLOR=vec4(rgb,alpha*.25)*tint;
}
