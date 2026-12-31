shader_type canvas_item;
uniform bool mask=false;
varying vec4 tint;
void vertex(){tint=COLOR;}
void fragment(){
    vec4 c=texture(TEXTURE,UV,-0.48);
    float rim=mask?smoothstep(.08,.62,c.r):smoothstep(.28,.83,c.r);
    COLOR=vec4(mix(vec3(.055,.043,.045),vec3(.92,.70,.38),rim*.88),c.a)*tint;
}
