import { useState } from 'react'
import AutocompleteSearch from './components/AutocompleteSearch'
import './App.css'

function App() {
  return (
    <div className="app">
      <header className="app-header">
        <h1>TipRanks</h1>
        <p>Search stocks and experts</p>
      </header>
      <main className="app-main">
        <AutocompleteSearch />
      </main>
    </div>
  )
}

export default App

