import { useEffect, useState } from "react";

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