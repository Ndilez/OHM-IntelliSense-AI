
import { Activity, Thermometer, Gauge, Radio } from 'lucide-react'

interface Sensor {
  name: string
  equipment: string
  value: string
  unit: string
  description: string
  icon: typeof Activity
  accent: string
}

const sensors: Sensor[] = [
  {
    name: 'Vibration',
    equipment: 'PUMP-001',
    value: '4.2',
    unit: 'mm/s',
    description: 'Demonstration reading',
    icon: Activity,
    accent: 'text-cyan-400 bg-cyan-500/10',
  },
  {
    name: 'Temperature',
    equipment: 'PUMP-001',
    value: '65',
    unit: '°C',
    description: 'Demonstration reading',
    icon: Thermometer,
    accent: 'text-amber-400 bg-amber-500/10',
  },
  {
    name: 'Pressure',
    equipment: 'PUMP-001',
    value: '5.0',
    unit: 'bar',
    description: 'Demonstration reading',
    icon: Gauge,
    accent: 'text-emerald-400 bg-emerald-500/10',
  },
]

export default function SensorMonitoring() {
  return (
    <section className="rounded-xl border border-slate-800 bg-slate-900/70 p-5">
      <div className="mb-5 flex items-center justify-between">
        <div>
          <h3 className="font-semibold text-white">Sensor Monitoring</h3>
          <p className="mt-1 text-xs text-slate-500">
            Pump PUMP-001 · Latest sample readings
          </p>
        </div>

        <Radio size={20} className="text-cyan-400" />
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        {sensors.map((sensor) => {
          const Icon = sensor.icon

          return (
            <article
              key={sensor.name}
              className="rounded-xl border border-slate-800 bg-slate-950/60 p-4"
            >
              <div className={`mb-4 inline-flex rounded-lg p-2 ${sensor.accent}`}>
                <Icon size={19} />
              </div>

              <p className="text-sm text-slate-400">{sensor.name}</p>

              <div className="mt-2 flex items-baseline gap-2">
                <span className="text-3xl font-bold text-white">
                  {sensor.value}
                </span>
                <span className="text-xs text-slate-500">
                  {sensor.unit}
                </span>
              </div>

              <p className="mt-3 text-xs text-slate-500">
                {sensor.description}
              </p>
            </article>
          )
        })}
      </div>
    </section>
  )
}
