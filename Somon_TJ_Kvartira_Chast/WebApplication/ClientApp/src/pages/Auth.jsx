import React, {useState} from 'react'
import axios from 'axios'

export default function Auth(){
  const [mode, setMode] = useState('login')
  const [form, setForm] = useState({username: '', password: '', email: '', firstName: '', lastName: ''})
  const [msg, setMsg] = useState('')

  const onChange = e => setForm({...form, [e.target.name]: e.target.value})

  async function submit(e){
    e.preventDefault()
    setMsg('')
    try{
      if(mode === 'login'){
        const res = await axios.post('/Account/Login', { username: form.username, password: form.password })
        if(res.data?.data?.token){
          localStorage.setItem('token', res.data.data.token)
          setMsg('Успешный вход')
        }
      } else {
        const res = await axios.post('/Account/Register', {
          username: form.username,
          password: form.password,
          confirmPassword: form.password,
          email: form.email,
          firstName: form.firstName,
          lastName: form.lastName
        })
        setMsg(res.data?.message || 'Зарегистрировано')
      }
    }catch(err){
      setMsg(err?.response?.data?.message || 'Ошибка')
    }
  }

  return (
    <div className="max-w-md mx-auto bg-white rounded shadow p-6">
      <div className="flex gap-4 mb-4">
        <button onClick={()=>setMode('login')} className={`px-3 py-2 rounded ${mode==='login'?'bg-blue-600 text-white':''}`}>Войти</button>
        <button onClick={()=>setMode('register')} className={`px-3 py-2 rounded ${mode==='register'?'bg-blue-600 text-white':''}`}>Регистрация</button>
      </div>
      <form onSubmit={submit}>
        {mode === 'register' && (
          <>
            <input name="firstName" value={form.firstName} onChange={onChange} placeholder="Имя" className="w-full mb-2 p-2 border rounded" />
            <input name="lastName" value={form.lastName} onChange={onChange} placeholder="Фамилия" className="w-full mb-2 p-2 border rounded" />
            <input name="email" value={form.email} onChange={onChange} placeholder="Email" className="w-full mb-2 p-2 border rounded" />
          </>
        )}
        <input name="username" value={form.username} onChange={onChange} placeholder="Логин" className="w-full mb-2 p-2 border rounded" />
        <input name="password" value={form.password} onChange={onChange} placeholder="Пароль" type="password" className="w-full mb-2 p-2 border rounded" />
        <div className="flex justify-end">
          <button className="px-4 py-2 bg-blue-600 text-white rounded">{mode==='login'? 'Войти' : 'Зарегистрироваться'}</button>
        </div>
      </form>
      {msg && <p className="mt-3 text-sm text-gray-700">{msg}</p>}
    </div>
  )
}
