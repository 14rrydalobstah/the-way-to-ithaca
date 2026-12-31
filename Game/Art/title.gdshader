shader_type canvas_item;
render_mode unshaded;
uniform bool ink_only = false;
varying vec4 tint;
void vertex(){tint=COLOR;}
void fragment(){
    vec4 c=texture(TEXTURE,UV);
    vec2 p=UV*vec2(1672.,941.);
    if(ink_only){
        COLOR=vec4(c.rgb,smoothstep(.012,.19,c.r-c.b))*tint;
    }else{
        if(p.x>156. && p.x<228. && p.y>415. && p.y<492.){
            c=texture(TEXTURE,UV-vec2(.05,0.));
        }
        if(p.x>234. && p.x<520. && p.y>410. && p.y<795. && c.r>c.b){
            c=texture(TEXTURE,vec2(.069+UV.x*.095,UV.y));
        }
        COLOR=c;
    }
}
