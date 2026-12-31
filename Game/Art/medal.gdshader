shader_type canvas_item;
uniform vec2 center;
void fragment(){
    vec2 offset = UV - vec2(0.5);
    vec3 ink = texture(TEXTURE,center + offset * 0.314).rgb;
    COLOR = vec4(ink,1.0-smoothstep(0.48,0.5,length(offset)));
}
