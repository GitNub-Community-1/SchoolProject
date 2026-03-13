import React from 'react'
import { Link } from 'react-router-dom'

export default function Header(){
  return (
    <header className="bg-white shadow">
      <div className="container mx-auto px-4 py-4 flex items-center justify-between">
        <Link to="/" className="text-xl font-bold">Somon.TJ — Недвижимость</Link>
        <nav className="space-x-4">
          <Link to="/auth" className="text-sm text-gray-700">Войти</Link>
        </nav>
      </div>
    </header>
  )
}
