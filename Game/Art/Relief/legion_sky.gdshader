shader_type canvas_item;
render_mode unshaded;
void fragment(){
    // Reframe the moon and island together without stretching the original disc.
    vec2 p=vec2(3048.,496.)+(UV*vec2(1100.,384.)-vec2(1100.,381.))/.526;
    vec3 sky=texture(TEXTURE,UV*vec2(.58,.68)+vec2(.035,.084)).rgb;
    vec3 horizon=texture(TEXTURE,max(p*TEXTURE_PIXEL_SIZE,vec2(0.))).rgb;
    COLOR=vec4(mix(sky,horizon,smoothstep(0.,18.,p.y)),1.);
}
