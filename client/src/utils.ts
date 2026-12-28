import { useEffect, useRef, useState } from "react";

export function randomSeed(): string {
    const [high, low] = crypto.getRandomValues(new Uint32Array(2));
    return String((high & 0xfffff) * 2 ** 32 + low)
}

export function useDebounce<T>(value: T, delay: number): T {
    const [debounced, setDebounced] = useState(value);


    useEffect(() => {
        const timer = setTimeout(() => setDebounced(value), delay);
        return () => clearTimeout(timer);
    }, [value, delay])
    return debounced;
}

export function useNearViewport<T extends Element>(rootMargin = "600px") {
    const ref = useRef<T | null>(null);
    const [near, setNear] = useState(false);

    useEffect(() => {
        const el = ref.current;
        if (!el) return;
        
        const observer = new IntersectionObserver(
            ([entry]) => setNear(entry.isIntersecting),
            { rootMargin }
        );
        observer.observe(el);
        return () => observer.disconnect();
    }, [rootMargin])
    return [ref, near] as const;
}