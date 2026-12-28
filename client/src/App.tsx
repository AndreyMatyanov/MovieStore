import { useMemo, useState } from 'react'
import './App.css'
import { randomSeed, useDebounce } from './utils'
import Toolbar from './components/Toolbar';
import type { MoviesParams, ViewMode } from './types';
import MovieTable from './components/MovieTable';
import MovieGallery from './components/MovieGallery';


function App() {

  const [lang, setLang] = useState('en_US');
  const [seed, setSeed] = useState(randomSeed);
  const [likes, setLikes] = useState(3);
  const [reviews, setReviews] = useState(3);
  const [view, setView] = useState<ViewMode>('table');
  
  const live = useMemo<MoviesParams>(
    () => ({seed: seed || '0', lang, likes, reviews}),
    [seed, lang, likes, reviews]
  )

  const params = useDebounce(live, 300)
    return (
      <>
      <Toolbar
        lang = {lang} onLang={setLang}
        seed = {seed} onSeed={setSeed}
        likes = {likes} onLikes={setLikes}
        reviews = {reviews} onReviews={setReviews}
        view={view} onView={setView}
      />
      {view === 'table'
      ? <MovieTable key={JSON.stringify(params)} params={params}/> 
      : <MovieGallery key={JSON.stringify(params)} params={params}/>}
      
      
      </>
    )
}

export default App
