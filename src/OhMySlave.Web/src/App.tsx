import { Routes, Route } from 'react-router-dom'
import Layout from './components/Layout'
import Dashboard from './pages/Dashboard'
import Teams from './pages/Teams'
import Agents from './pages/Agents'
import Tasks from './pages/Tasks'
import LlmProviders from './pages/LlmProviders'
import Badges from './pages/Badges'
import Metrics from './pages/Metrics'
import Monitor from './pages/Monitor'
import Settings from './pages/Settings'
import Templates from './pages/Templates'

interface AppProps {
  toggleColorMode: () => void
  mode: 'light' | 'dark'
}

function App({ toggleColorMode, mode }: AppProps) {
  return (
    <Routes>
      <Route path="/" element={<Layout toggleColorMode={toggleColorMode} mode={mode} />}>
        <Route index element={<Dashboard />} />
        <Route path="teams" element={<Teams />} />
        <Route path="templates" element={<Templates />} />
        <Route path="agents" element={<Agents />} />
        <Route path="tasks" element={<Tasks />} />
        <Route path="llm-providers" element={<LlmProviders />} />
        <Route path="badges" element={<Badges />} />
        <Route path="metrics" element={<Metrics />} />
        <Route path="monitor" element={<Monitor />} />
        <Route path="settings" element={<Settings />} />
      </Route>
    </Routes>
  )
}

export default App
