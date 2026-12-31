shader_type canvas_item;
render_mode unshaded;
void fragment(){
    vec2 p=floor(FRAGCOORD.xy);
    float grain=fract(52.982*fract(dot(p,vec2(.06711,.00584))));
    float fleck=step(.984,grain);
    COLOR=vec4(mix(vec3(.02,.012,.01),vec3(.97,.70,.43),step(.54,grain)),.019*abs(grain-.5)*2.+fleck*.036);
}
