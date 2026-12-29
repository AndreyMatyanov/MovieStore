import { Fragment, useState } from "react";
import type { MoviesParams } from "../types";
import { fetchMovies } from "../Api";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import MovieDetails from "./MovieDetails";

export default function MovieTable({params}: {params: MoviesParams}){
    const [page, setPage] = useState(1);
    const [openIndex, setOpenIndex] = useState<number | null>(null);

    const {data, isPending, error} = useQuery({
        queryKey: [`movies`, params, page],
        queryFn: () => fetchMovies(params, page),
        placeholderData: keepPreviousData
    });

    function goTo(next: number) {
        setPage(Math.max(1, Math.floor(next) || 1))
        setOpenIndex(null)
    }

    const first = Math.max(1, page-2);
    const pageNumbers = Array.from({length: 5}, (_, i) => first + i);

    if (isPending) return <p>Loading...</p>
    if (error) return <p>Error: {error.message}</p>

    return (
        <div className="table-scroll">
            <table className="movies">
                <thead>
                    <tr>
                        <th>#</th><th>Title</th><th>Actors</th><th>Year</th><th>Genre</th>
                    </tr>
                </thead>
                <tbody>
                    {data.items.map((m) => (
                        <Fragment key={m.movie.index}>
                            <tr
                                className="movie-row"
                                onClick={() => setOpenIndex(openIndex === m.movie.index? null: m.movie.index)}
                            >
                                <td>{m.movie.index}</td>
                                <td>{m.movie.title}</td>
                                <td>{m.movie.actors.join(', ')}</td>
                                <td>{m.movie.year}</td>
                                <td>{m.movie.genre}</td>
                            </tr>
                            {openIndex === m.movie.index && (
                                <tr>
                                    <td colSpan={5}><MovieDetails complect={m}/></td>
                                </tr>
                            )}
                        </Fragment>
                    ))}
                </tbody>
            </table>

            <nav className="pager">
                <button disabled={page === 1} onClick={() => goTo(page-1)}>‹</button>
                {pageNumbers.map((n) =>(
                    <button key={n} disabled={n === page} onClick={()=> goTo(n)}>{n}</button>
                ))}
                <button onClick={() => goTo(page + 1)}>›</button>
                <input
                    type="number" min={1}
                    value={page}
                    onChange={(e) => goTo(Number(e.target.value))}
                />
            </nav>
        </div>
    )
}