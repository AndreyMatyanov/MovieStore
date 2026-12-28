import { useInfiniteQuery } from "@tanstack/react-query";
import type { MoviesParams } from "../types";
import { fetchMovies } from "../Api";
import { useEffect, useRef } from "react";
import MovieCard from "./MovieCard";

export default function MovieGallery({params}: {params: MoviesParams}){
    const sentinel = useRef<HTMLDivElement | null>(null);
    const {
        data, fetchNextPage, hasNextPage, isFetchingNextPage, isPending, error,
    } = useInfiniteQuery({
        queryKey: ['movies-gallery', params],
        queryFn: ({ pageParam }) => fetchMovies(params, pageParam),
        initialPageParam: 1,
        getNextPageParam: (lastPage) => lastPage.page + 1,
    });

    useEffect(() => {
        const el = sentinel.current;
        if (!el) return;

        const observer = new IntersectionObserver(
            (entries) => {
                if (entries[0].isIntersecting && hasNextPage && !isFetchingNextPage) {
                    fetchNextPage();
                }
            },
            { rootMargin: "400px" }
        );

        observer.observe(el);
        return () => observer.disconnect();
    }, [data, hasNextPage, isFetchingNextPage, fetchNextPage])
    if (isPending) return;
    if (error) return;

    const items = data.pages.flatMap((p) => p.items);

    return (
    <>
        <div className="gallery">
            {items.map((c) => (
                <MovieCard key={c.movie.index} complect={c} />
            ))}
        </div>
        <div ref={sentinel} />
        {isFetchingNextPage && <p>Loading</p>}
    </>
    )
}