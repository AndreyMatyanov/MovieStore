import type { Complect } from "../types";
import TrailerPlayer from "./TrailerPlayer";

export default function MovieDetails({complect}: {complect: Complect}){
    return (
        <div className="details">
            <TrailerPlayer trailer={complect.trailer}/>
            <div className="details-info">
                <h3>{complect.movie.title} <small>({complect.movie.year}, {complect.movie.genre})</small></h3>
                <p className="details-meta">
                    <span>♥ {complect.movie.likes}</span> · Directed by {complect.movie.directedBy}
                </p>
                <p>Cast: {complect.movie.actors.join(', ')}</p>

                <h4>Reviews</h4>
                {complect.movie.reviews.length === 0 && <div className="details-meta"><p>No reviews</p></div>}
                <div className="reviews-list">
                    {complect.movie.reviews.map((r, i) => (
                        <blockquote className="review" key={i}>
                            <p>{r.text}</p>
                            <footer>{r.author} {r.company}</footer>
                        </blockquote>
                    ))}
                </div>
            </div>
        </div>
    )
}