import type { LocalesResponse, MoviesPage, MoviesParams } from "./types";

const PAGE_SIZE = 20

export async function fetchLocales(): Promise<LocalesResponse> {
    const response = await fetch('/api/locales');

    if(!response.ok){
        throw new Error(`HTTP ${response.status}`)
    }

    return response.json();
}

export async function fetchMovies(
    params: MoviesParams,
    page: number,
): Promise<MoviesPage> {
    const query = new URLSearchParams({
        seed: params.seed,
        lang: params.lang,
        likes: String(params.likes),
        reviews: String(params.reviews),
        page: String(page),
        pageSize: String(PAGE_SIZE)
    })

    const response = await fetch(`/api/movies?${query}`)

    if (!response.ok){
        throw new Error(`HTTP ${response.status}`)
    }

    return response.json()  
}