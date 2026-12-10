
import { useState } from 'react'
import { BrainCircuit, Play, Loader2 } from 'lucide-react'
import { useAnomalyAnalysis } from '../hooks/useAnomalyAnalysis'

interface RunAnalysisProps {
  equipmentId: string
  onAnalysisComplete: () => void
}

export default function RunAnalysis({
  equipmentId,
  onAnalysisComplete,
}: RunAnalysisProps) {
  const {
    runAnalysis,
    loading,
    error,
    result,
  } = useAnomalyAnalysis()

  const [startTime, setStartTime] = useState('2026-12-03T02:29')
  const [endTime, setEndTime] = useState('2026-12-03T02:31')

  async function handleAnalysis() {
    try {
      await runAnalysis(
        equipmentId,
        `${startTime}:00`,
        `${endTime}:00`
      )

      onAnalysisComplete()
    } catch {
      // The hook already captures and displays the error.
    }
  }

  return (
    <section className="rounded-xl border border-cyan-500/20 bg-slate-900 p-5">
      <div className="mb-5 flex items-center gap-3">
        <div className="rounded-lg bg-cyan-500/10 p-3 text-cyan-400">
          <BrainCircuit size={24} />
        </div>

        <div>
          <h2 className="font-semibold text-white">
            AI Condition Analysis
          </h2>
          <p className="text-sm text-slate-400">
            Run an Isolation Forest assessment
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <div>
          <label className="mb-2 block text-sm text-slate-400">
            Start time
          </label>
          <input
            type="datetime-local"
            value={startTime}
            onChange={event => setStartTime(event.target.value)}
            className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3 text-white"
          />
        </div>

        <div>
          <label className="mb-2 block text-sm text-slate-400">
            End time
          </label>
          <input
            type="datetime-local"
            value={endTime}
            onChange={event => setEndTime(event.target.value)}
            className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3 text-white"
          />
        </div>
      </div>

      <button
        onClick={handleAnalysis}
        disabled={loading || !equipmentId || !startTime || !endTime || new Date(endTime) <= new Date(startTime)}
        className="mt-5 flex items-center gap-2 rounded-lg bg-cyan-500 px-5 py-3 font-semibold text-slate-950 transition hover:bg-cyan-400 disabled:cursor-not-allowed disabled:opacity-50"
      >
        {loading ? (
          <>
            <Loader2 size={18} className="animate-spin" />
            Analysing...
          </>
        ) : (
          <>
            <Play size={18} />
            Run AI Analysis
          </>
        )}
      </button>

      {error && (
        <p className="mt-4 text-sm text-red-400">
          Analysis failed: {error}
        </p>
      )}

      {result && (
        <div className="mt-4 rounded-lg border border-emerald-500/20 bg-emerald-500/10 p-4">
          <p className="font-medium text-emerald-400">
            {result.message}
          </p>
          <p className="mt-1 text-sm text-slate-300">
            Assessments saved: {result.assessmentsSaved}
          </p>
        </div>
      )}
    </section>
  )
}
