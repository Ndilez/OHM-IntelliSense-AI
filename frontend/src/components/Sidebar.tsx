
import {
  Activity,
  Gauge,
  Boxes,
  Radio,
  BrainCircuit,
  ClipboardList,
  Settings,
  Wrench,
  ChevronRight,
  Factory,
} from 'lucide-react'

const navigation = [
  { name: 'Overview', icon: Gauge, active: true },
  { name: 'Equipment', icon: Boxes, active: false },
  { name: 'Sensors', icon: Radio, active: false },
  { name: 'Anomaly Detection', icon: BrainCircuit, active: false },
  { name: 'Maintenance', icon: Wrench, active: false },
  { name: 'Reports', icon: ClipboardList, active: false },
]

export default function Sidebar() {
  return (
    <aside className="flex min-h-screen w-64 flex-col border-r border-slate-800 bg-slate-950 text-slate-300">
      <div className="flex items-center gap-3 border-b border-slate-800 px-6 py-6">
        <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-cyan-500/10 text-cyan-400">
          <Activity size={25} />
        </div>

        <div>
          <h1 className="text-sm font-bold tracking-wide text-white">
            OHM IntelliSense
          </h1>
          <p className="mt-1 text-xs text-slate-500">
            Industrial AI Platform
          </p>
        </div>
      </div>

      <div className="px-4 py-6">
        <p className="mb-3 px-3 text-xs font-semibold uppercase tracking-widest text-slate-500">
          Workspace
        </p>

        <nav className="space-y-1">
          {navigation.map((item) => {
            const Icon = item.icon

            return (
              <button
                key={item.name}
                type="button"
                className={`flex w-full items-center justify-between rounded-lg px-3 py-3 text-sm transition ${
                  item.active
                    ? 'bg-cyan-500/10 font-semibold text-cyan-400'
                    : 'text-slate-400 hover:bg-slate-900 hover:text-white'
                }`}
              >
                <span className="flex items-center gap-3">
                  <Icon size={18} />
                  {item.name}
                </span>

                {item.active && <ChevronRight size={16} />}
              </button>
            )
          })}
        </nav>
      </div>

      <div className="mt-auto space-y-4 border-t border-slate-800 p-4">
        <div className="rounded-xl border border-slate-800 bg-slate-900/60 p-4">
          <div className="mb-2 flex items-center gap-2 text-cyan-400">
            <Factory size={17} />
            <span className="text-xs font-semibold">System Status</span>
          </div>
          <p className="text-xs text-slate-400">
            Industrial monitoring workspace
          </p>
        </div>

        <button
          type="button"
          className="flex w-full items-center gap-3 rounded-lg px-3 py-2 text-sm text-slate-400 hover:bg-slate-900 hover:text-white"
        >
          <Settings size={18} />
          Settings
        </button>
      </div>
    </aside>
  )
}
