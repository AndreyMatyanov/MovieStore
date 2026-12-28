import { useEffect, useRef, useState } from "react";
import type { Trailer } from "../types";
import gsap from "gsap";
import { useNearViewport } from "../utils";


const FILTERS: Record<string, string> = {
    warm: "hue-rotate(-15deg) saturate(1.3) contrast(1.1) brightness(1)",
    cold: "hue-rotate(25deg) saturate(0.8) contrast(1.15) brightness(0.9)",
    faded: "saturate(0.5) contrast(1.2) brightness(0.95)",
    punchy: "saturate(1.2) contrast(1.4) brightness(0.9)",
    noir: "saturate(0.1) contrast(1.5) brightness(0.85)",
};

const FX_COLORS: Record<string, string> = {
    dipToBlack: "#000",
    flash: "#fff",
};

const FX_DURATIONS: Record<string, number> = {
    dipToBlack: 0.5,
    flash: 0.2,
};

const FADE_DURATION = 0.4;

export default function TrailerPlayer({trailer}: {trailer: Trailer}){
    const shot = trailer.shots[trailer.shots.length-1];
    const title = trailer.cards[trailer.cards.length - 1].text;
    const time = shot.startPosition + (shot.duration * shot.speed) / 2;

    const videos = useRef<(HTMLVideoElement | null)[]>([])
    const fx = useRef<HTMLDivElement | null>(null)
    const cards = useRef<(HTMLDivElement | null)[]>([])
    const texts = useRef<(HTMLDivElement | null)[]>([])
    const [rootRef, near] = useNearViewport<HTMLDivElement>();

    const [isPlaying, setIsPlaying] = useState(false);

useEffect(() => {
    if (!isPlaying) return;


    let cancelled =false;
    let tl: gsap.core.Timeline | null = null;

    const starts: number[] = [];
    let acc = 0;
    trailer.shots.forEach((s) => {
        starts.push(acc);
        acc += s.duration;
    });

    const showOnly = (i: number) => {
        videos.current.forEach((v, idx) => {
            if (!v) return;
            if (idx === i) {
                v.style.opacity = "1";
            } else {
                v.style.opacity = "0";
                v.pause();
            }
        });
    };

    const prepare = (i: number) =>
        new Promise<void>((resolve) => {
            const v = videos.current[i];
            if (!v) {resolve(); return}

            const seek = () => {
                v.addEventListener("seeked", () => resolve(), {once: true})
                v.currentTime = trailer.shots[i].startPosition
            };

            if (v.readyState >= 1){
                seek();
            } else {
                v.addEventListener("loadedmetadata", seek, {once: true})
            }
        });

    const showShot = (i: number) => {
        const video = videos.current[i];
        const s = trailer.shots[i];
        if (!video) return;

        const isFadeIn = trailer.shots[i - 1]?.transition === "fade"

        video.playbackRate = s.speed;
        gsap.fromTo(video, {scale: 1}, {scale: s.zoom, duration: s.duration, ease: "none"})
        video.play().catch(() => {})

        if (isFadeIn) {
            gsap.fromTo(
                video,
                {opacity: 0},
                {opacity: 1, duration: FADE_DURATION, onComplete: () => showOnly(i)}
            )
        } else {
            showOnly(i)
        }
    };

    Promise.all(trailer.shots.map((_, i) => prepare(i))).then(() => {
        if (cancelled) return;

        const timeline = gsap.timeline()
        tl = timeline;

        starts.forEach((start, i) => {
            timeline.call(showShot, [i], start);

            const t = trailer.shots[i].transition;
            const color = FX_COLORS[t];
            if (!color || !fx.current) return;

            const half = FX_DURATIONS[t] / 2;
            const end = start + trailer.shots[i].duration;

            timeline.set(fx.current, { backgroundColor: color }, end - half);
            timeline.to(fx.current, { opacity: 1, duration: half }, end - half);
            timeline.to(fx.current, { opacity: 0, duration: half }, end);
        });

        trailer.cards.forEach((c, i) => {
            const el = cards.current[i];
            if (!el) return;

            timeline.set(el, {opacity: 1}, c.start)
            const text = texts.current[i];
            if (!text) return;
            const d = 0.5;
            switch (c.animation) {
                case "zoom":
                    timeline.fromTo(text, { scale: 1 + 0.4 * c.intensity, opacity: 0 },
                            { scale: 1, opacity: 1, duration: d }, c.start);
                    break;
                case "slideUp":
                    timeline.fromTo(text, { y: 20 * c.intensity, opacity: 0 },
                            { y: 0, opacity: 1, duration: d }, c.start);
                    break;
                case "blurIn":
                    timeline.fromTo(text, {filter: `blur(${8 * c.intensity}px)`, opacity: 0},
                        {filter: "blur(0px)", opacity: 1, duration: d}, c.start);
                    break;
                case "charByChar": {
                    const chars = text.querySelectorAll(".trailer-char");
                    if (chars.length === 0) break;

                    timeline.fromTo(chars, { opacity: 0 },
                                    { opacity: 1, duration: 0.05, stagger: Math.min(0.05, 0.6 / chars.length) },
                                    c.start);
                    break;
                }
                default:
                    timeline.fromTo(text, {opacity: 0}, {opacity: 1, duration: d}, c.start)
            }
            timeline.set(el, {opacity: 0}, c.start + c.duration)
        })
        timeline.call(() => setIsPlaying(false), [], trailer.duration);
    });

    return () => {
        cancelled = true
        tl?.kill();
        videos.current.forEach((v) => {
            if (!v) return;
            gsap.killTweensOf(v);
            v.pause();
        });
    };
}, [isPlaying, trailer]);


    return (
        <div className="trailer" ref={rootRef}>
            {isPlaying ? (
                <div className="trailer-stage" >
                    {trailer.shots.map((s, i) => (
                        <video
                            key={i}
                            src={`/clips/${s.file}`}
                            muted
                            playsInline
                            preload="auto"
                            ref={(el) => { videos.current[i] = el }}
                            style = {{ filter: FILTERS[trailer.colorCorrection]}}
                            className="trailer-shot"
                        />
                    ))}
                    <div className="trailer-fx" ref={fx} />
                    <div className="trailer-cards">
                        {trailer.cards.map((c, i) => (
                            <div
                            key = {i}
                            className = {`trailer-card trailer-card-${c.position}`}
                            ref={(el) => { cards.current[i] = el }}
                            >
                                <div className="trailer-card-text" ref={(el) => {texts.current[i] = el}}>
                                    {c.animation === "charByChar"
                                    ? Array.from(c.text).map((ch, k) => (
                                        <span key={k} className="trailer-char">{ch}</span>
                                    )) : c.text}
                                </div>
                            </div>
                        ))}
                    </div>
                </div>
            ): (
                <div className="trailer-stage">
                    {near && (
                        <video
                            src={`/clips/${shot.file}#t=${time}`}
                            preload="metadata"
                            muted
                            playsInline
                            className="trailer-poster"
                            style = {{ filter: FILTERS[trailer.colorCorrection]}}
                        />
                    )}
                    <div className="trailer-title">{title}</div>
                </div>
            )
            }
            <button type="button" className="trailer-play" onClick={() => setIsPlaying(!isPlaying)}>{isPlaying ? "❚❚": "▶"}</button>
        </div>
)
}