export interface Locale {
    code: string,
    displayName: string,
}

export interface LocalesResponse {
    items: Locale[],
}

export interface MoviesParams {
    seed: string,
    lang: string,
    likes: number,
    reviews: number,
}

export interface MoviesPage {
    page: number,
    pageSize: number,
    items: Complect[]
}

export interface Complect {
    movie: Movie,
    trailer: Trailer,
}

export interface Movie{
    index: number,
    title: string,
    actors: string[],
    directedBy: string,
    year: number,
    genre: string,
    likes: number,
    reviews: Review[]
}

export interface Review{
    text: string,
    author: string,
    company: string,
}

export interface Trailer{
    duration: number,
    shots: Shot[],
    cards: Card[],
    colorCorrection: string
}

export interface Shot{
    file: string,
    duration: number,
    startPosition: number,
    speed: number,
    zoom: number,
    transition: string,
}

export interface Card{
    text: string,
    start: number,
    duration: number,
    animation: string,
    position: string,
    intensity: number,
}

export type ViewMode = `table` | `gallery`