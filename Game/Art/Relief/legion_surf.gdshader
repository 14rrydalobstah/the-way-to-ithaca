shader_type canvas_item;
render_mode unshaded;
uniform float waterline;
void fragment(){
    // The foreground samples the very same water, at the very same coordinates.
    // Only the wave crest occludes the silhouette, never the reverse.
    vec4 water=texture(TEXTURE,UV);
    float cover=step(waterline,UV.y);
    if(abs(UV.y-waterline)<.109){
        vec2 horizon=vec2(UV.x,waterline);
        float crest=0.;
        for(int i=0;i<12;i++){
            float height=float(i)*.008;
            float foam=texture(TEXTURE,horizon-vec2(0.,height)).g;
            crest=max(crest,height*smoothstep(.086,.26,foam));
        }
        cover=smoothstep(-.014,.003,UV.y-waterline+crest);
    }
    COLOR=vec4(water.rgb,cover);
}
