import React, {useEffect, useState} from 'react'
import axios from 'axios'
import { motion } from 'framer-motion'

export default function Home(){
  const [listings, setListings] = useState([])
  const [loading, setLoading] = useState(false)

  useEffect(()=>{
    fetchListings()
  },[])

  async function fetchListings(){
    setLoading(true)
    try{
      const res = await axios.get('/api/listings')
      setListings(res.data.data || [])
    }catch(e){
      console.error(e)
    }finally{ setLoading(false) }
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold">Каталог недвижимости</h1>
        <div className="space-x-2">
          <input placeholder="Поиск" className="px-3 py-2 border rounded" />
          <button className="px-4 py-2 bg-blue-600 text-white rounded">Поиск</button>
        </div>
      </div>

      {loading && <p>Загрузка...</p>}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
        {listings.map(l => (
          <motion.div key={l.id} className="bg-white rounded shadow p-4" whileHover={{ y: -6 }}>
            <div className="h-40 bg-gray-200 rounded mb-3" />
            <h3 className="font-semibold text-lg">{l.title}</h3>
            <p className="text-sm text-gray-600">{l.description}</p>
            <div className="mt-3 flex items-center justify-between">
              <div className="text-sm text-gray-800">{l.price ?? "Цена не указана"} сом</div>
              <div className="text-xs text-gray-500">{l.city}</div>
            </div>
          </motion.div>
        ))}
      </div>
    </div>
  )
}
