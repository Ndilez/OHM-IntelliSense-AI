
import type { LucideIcon } from 'lucide-react'
import { TrendingUp, TrendingDown } from 'lucide-react'

interface MetricCardProps {
  title: string
  value: string
  unit?: string
  description: string
  icon: LucideIcon
  trend?: string
  trendDirection?: 'up' | 'down' | 'neutral'
  accent: 'cyan' | 'emerald' | 'amber' | 'rose'
}

const accentStyles = {
  cyan: 'bg-cyan-500/10 text-cyan-400',
  emerald: 'bg-emerald-500/10 text-emerald-400',
  amber: 'bg-amber-500/10 text-amber-400',
  rose: 'bg-rose-500/10 text-rose-400',
}

export default function MetricCard({
  title,
  value,
  unit,
  description,
  icon: Icon,
  trend,
  trendDirection = 'neutral',
  accent,
}: MetricCardProps) {
  return (
    <article className="rounded-xl border border-slate-800 bg-slate-900/70 p-5 transition hover:border-slate-700">
      <div className="flex items-center justify-between">
        <p className="text-sm font-medium text-slate-400">{title}</p>

        <div className={`rounded-lg p-2 ${accentStyles[accent]}`}>
          <Icon size={20} />
        </div>
      </div>

      <div className="mt-5 flex items-baseline gap-2">
        <h3 className="text-3xl font-bold tracking-tight text-white">
          {value}
        </h3>
        {unit && <span className="text-sm text-slate-500">{unit}</span>}
      </div>

      <div className="mt-4 flex items-center justify-between gap-2">
        <p className="text-xs text-slate-500">{description}</p>

        {trend && (
          <span className={`flex items-center gap-1 text-xs font-medium ${
            trendDirection === 'up'
              ? 'text-rose-400'
              : trendDirection === 'down'
                ? 'text-emerald-400'
                : 'text-slate-400'
          }`}>
            {trendDirection === 'up' ? (
              <TrendingUp size={14} />
            ) : trendDirection === 'down' ? (
              <TrendingDown size={14} />
            ) : null}
            {trend}
          </span>
        )}
      </div>
    </article>
  )
}
