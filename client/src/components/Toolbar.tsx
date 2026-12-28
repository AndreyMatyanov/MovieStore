import { useQuery } from "@tanstack/react-query";
import type { ViewMode } from "../types";
import { randomSeed } from "../utils";
import { fetchLocales } from "../Api";

interface Props {
    lang: string,
    onLang: (value: string) => void,
    seed: string,
    onSeed: (value: string) => void,
    likes: number,
    onLikes: (value: number) => void,
    reviews: number,
    onReviews: (value: number) => void,
    view: ViewMode,
    onView: (value: ViewMode) => void,
}

export default function Toolbar(p: Props){
    const {data, isLoading, error } = useQuery({
        queryKey: [`locales`],
        queryFn: fetchLocales
    })

    return (
        <div className = "toolbar">
            <label>
                Language
                <select value={p.lang} onChange={(e) => p.onLang(e.target.value)}>
                    {isLoading && <option>Loading...</option>}
                    {data?.items.map((locale) => (
                        <option key={locale.code} value={locale.code}>
                            {locale.displayName}
                        </option>
                    ))}
                </select>
                {error && <span>Error: {error.message}</span>}
            </label>

            <label>
                Seed
                <input 
                    value={p.seed} 
                    inputMode="numeric" 
                    maxLength={18}
                    onChange={(e) => p.onSeed(e.target.value.replace(/\D/g, ''))}
                />
            </label>
            <button type="button" onClick={() => p.onSeed(randomSeed())}>Random</button>

            <label>
                Likes: {p.likes}
                <input
                    type="range" min={0} max={10} step={0.1}
                    value={p.likes}
                    onChange={(e) => p.onLikes(Number(e.target.value))}
                />
            </label>

            <label>
                Review: {p.reviews}
                <input
                    type="range" min={0} max={10} step={0.1}
                    value={p.reviews}
                    onChange={(e) => p.onReviews(Number(e.target.value))}
                />
            </label>

            <div className="toolbar-views">
                <button type="button" disabled={p.view === 'table'} onClick={() =>p.onView('table')}>Table</button>
                <button type="button" disabled={p.view === 'gallery'} onClick={() =>p.onView('gallery')}>Gallery</button>
            </div>
        </div>
    )
}