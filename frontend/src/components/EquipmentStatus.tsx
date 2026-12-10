
import {
  Activity,
  CheckCircle2,
  AlertTriangle,
  Clock,
} from 'lucide-react'

import type { Equipment } from '../types/equipment'

interface EquipmentStatusProps {
  equipment: Equipment[]
  loading: boolean
  error: string | null
}

export default function EquipmentStatus({
  equipment,
  loading,
  error,
}: EquipmentStatusProps) {
  return (
    <section className="overflow-hidden rounded-xl border border-slate-800 bg-slate-900/70">
      <div className="flex items-center justify-between border-b border-slate-800 px-5 py-5">
        <div>
          <h3 className="font-semibold text-white">Equipment Overview</h3>
          <p className="mt-1 text-xs text-slate-500">
            Live equipment records from SQL Server
          </p>
        </div>

        <Activity size={20} className="text-cyan-400" />
      </div>

      <div className="divide-y divide-slate-800">
        {loading && (
          <p className="p-5 text-sm text-slate-400">
            Loading equipment...
          </p>
        )}

        {error && (
          <p className="p-5 text-sm text-rose-400">
            {error}
          </p>
        )}

        {!loading && !error && equipment.length === 0 && (
          <p className="p-5 text-sm text-slate-400">
            No equipment records found.
          </p>
        )}

        {!loading && !error && equipment.map((item) => (
          <div
            key={item.id}
            className="flex flex-wrap items-center justify-between gap-4 px-5 py-4 transition hover:bg-slate-800/40"
          >
            <div className="flex items-center gap-3">
              <div className="rounded-lg bg-slate-800 p-3 text-cyan-400">
                <Activity size={19} />
              </div>

              <div>
                <p className="text-sm font-medium text-white">
                  {item.name}
                </p>
                <p className="mt-1 text-xs text-slate-500">
                  {item.equipmentCode} · {item.manufacturer} {item.model}
                </p>
              </div>
            </div>

            <div className="flex flex-col items-end gap-2">
              {item.isOperational ? (
                <span className="rounded-full bg-emerald-500/10 px-3 py-1 text-xs font-medium text-emerald-400">
                  <CheckCircle2 size={12} className="mr-1 inline" />
                  Operational
                </span>
              ) : (
                <span className="rounded-full bg-amber-500/10 px-3 py-1 text-xs font-medium text-amber-400">
                  <AlertTriangle size={12} className="mr-1 inline" />
                  Not Operational
                </span>
              )}

              <p className="flex items-center gap-1 text-xs text-slate-500">
                <Clock size={12} />
                {new Date(item.installationDate).toLocaleDateString()}
              </p>
            </div>
          </div>
        ))}
      </div>
    </section>
  )
}
