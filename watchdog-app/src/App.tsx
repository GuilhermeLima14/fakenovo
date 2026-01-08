import { useState } from 'react'
import './App.css'
import { useHealthHub } from './hooks/useHealthCheckHub'
import viteLogo from '/vite.svg'
import reactLogo from './assets/react.svg'
import { Button } from './components/ui/button'


function App() {
  const [count, setCount] = useState(0)
  const healthy = useHealthHub();

  return (
    <div className="min-h-screen flex flex-col items-center justify-center">
      <div className="flex justify-center mb-4">
        <a href="https://vite.dev" target="_blank">
          <img src={viteLogo} className="logo h-40 w-auto" alt="Vite logo" />
        </a>
        <a href="https://react.dev" target="_blank">
          <img src={reactLogo} className="logo react h-40 w-auto" alt="React logo" />
        </a>
      </div>
      <h1>Vite + React</h1>
      <div className="card my-4">
        <Button className="py-5 bg-stone-800" onClick={() => setCount((count) => count + 1)}>
          count is {count}
        </Button>

        <Button
          onClick={() => null}
          className={`mx-4 py-5 mb-4 ${healthy === "Healthy" ? "bg-green-500" : "bg-stone-800"}`}
        >
          .NET Backend is {healthy}
        </Button>

        <p>
          Edit <code>src/App.tsx</code> and save to test HMR
        </p>
      </div>
      <p className="read-the-docs mb-4">
        Click on the Vite and React logos to learn more
      </p>
      <h1 className="text-3xl font-bold underline">
        Hello world!
      </h1>
    </div>
  )
}


export default App
