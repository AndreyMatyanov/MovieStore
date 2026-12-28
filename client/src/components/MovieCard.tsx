import { memo, useState } from "react";
import type { Complect } from "../types";
import TrailerPlayer from "./TrailerPlayer";

function MovieCard({complect}: {complect: Complect}) {
    const [open, setOpen] = useState(false);
    
    return (
        <article className={`card ${open ? "is-open" : ""}`}>
            <TrailerPlayer trailer={complect.trailer}/>
            <div className="card-body">
                <h3>
                    <span className="card-index">{complect.movie.index} · {complect.movie.title}</span>
                </h3>
                <p className="card-meta">{complect.movie.year} · {complect.movie.directedBy}</p>
                <p>{complect.movie.actors.join(", ")}</p>

                <button type="button" className="card-toggle" onClick={() => setOpen(!open)}>
                    {open ? "Hide likes and reviews" : "Show likes and reviews"}
                </button>
                {open && (
                <div className="card-extra">
                    <p className="details-meta"><span className="likes">♥ {complect.movie.likes}</span></p>
                    {complect.movie.reviews.length === 0 && <p className="details-meta">No reviews</p>}
                    {complect.movie.reviews.map((r, i) => (
                        <blockquote className="review" key={i}>
                            <p>{r.text}</p>
                            <footer>{r.author}, {r.company}</footer>
                        </blockquote>
                        ))}
                    </div>
                )}
            </div>
        </article>
    )
}

export default memo(MovieCard);