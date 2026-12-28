import type { Complect } from "../types";
import TrailerPlayer from "./TrailerPlayer";

export default function MovieDetails({complect}: {complect: Complect}){
    return (
        <div className="details">
            <TrailerPlayer trailer={complect.trailer}/>
            <div>
                <h3>{complect.movie.title} <small>({complect.movie.year}, {complect.movie.genre})</small></h3>
                <p>Likes: {complect.movie.likes}</p>
                <p>Cast: {complect.movie.actors.join(', ')}</p>

                <h4>Reviews</h4>
                {complect.movie.reviews.length === 0 && <p>No reviews</p>}
                {complect.movie.reviews.map((r, i) => (
                    <blockquote key={i}>
                        <p>{r.text}</p>
                        <footer>{r.author} {r.company}</footer>
                    </blockquote>
                ))}
            </div>
        </div>
    )
}