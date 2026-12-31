shader_type canvas_item;
render_mode unshaded;
uniform bool foreground=false;
float hash(vec2 p){return fract(sin(dot(p,vec2(41.13,73.71)))*4375.5);}
float noise(vec2 p){
    vec2 a=floor(p),b=smoothstep(vec2(0.),vec2(1.),fract(p));
    return mix(mix(hash(a),hash(a+vec2(1,0)),b.x),mix(hash(a+vec2(0,1)),hash(a+vec2(1)),b.x),b.y);
}
void fragment(){
    vec2 p=UV*vec2(1100.,265.);
    vec2 q=p-vec2(465.,96.);
    float t=TIME;
    vec3 gold=vec3(1.,.808,.506);
    float d=length(q);
    float y=p.y-130.;
    vec4 outc=vec4(gold,.19*exp(-d*d/5400.));
    if(foreground){
        float h=p.y-241.+4.*sin(p.x*.048+t*1.5)+2.*sin(p.x*.113-t);
        float h2=h-9.+3.*sin(p.x*.067+t);
        float foam=smoothstep(.36,.63,noise(vec2(p.x*.04+t*.35,3.)));
        vec3 sea=mix(vec3(.04,.10,.17),vec3(.12,.24,.32),exp(-abs(h)*.18));
        sea=mix(sea,gold,(1.-smoothstep(.2,1.15,abs(h)))*(.35+.6*foam));
        sea+=vec3(.34,.51,.55)*(1.-smoothstep(.2,1.,abs(h2)))*(1.-foam);
        outc=vec4(sea,smoothstep(-1.,.3,h));
    }else if(y<0.){
        float clay=noise(p*.14)*.13+noise(p*.65)*.16+step(.85,hash(floor(p)))*.09;
        if(d<45.)outc=vec4(gold*(1.09-clay),1.-smoothstep(43.8,45.,d));
    }else{
        float u=y/130.;
        float ripple=noise(vec2(p.x/(10.+22.*u)+.48*sin(t+y),y/(1.+.028*y)*2.8+t*.56));
        float streak=smoothstep(.53,.84,ripple);
        float path=exp(-pow(abs(q.x)/(36.+u*113.),2.));
        vec3 water=mix(vec3(.19,.34,.43),vec3(.033,.101,.187),u);
        water+=vec3(.22,.31,.34)*streak*.55;
        water+=gold*path*(.09+streak*.54);
        outc=vec4(water,.85*smoothstep(0.,6.,y));
    }
    COLOR=outc;
}
