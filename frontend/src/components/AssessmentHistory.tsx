
import type { AnomalyAssessment } from '../types/assessment'

interface AssessmentHistoryProps {
  assessments: AnomalyAssessment[]
  loading: boolean
  error: string | null
}

export default function AssessmentHistory({
  assessments,
  loading,
  error,
}: AssessmentHistoryProps) {
  if (loading) {
    return (
      <p className="text-slate-400">
        Loading AI assessment history...
      </p>
    )
  }

  if (error) {
    return (
      <p className="text-red-400">
        Unable to load assessments: {error}
      </p>
    )
  }

  return (
    <section className="rounded-xl border border-slate-700 bg-slate-900 p-5">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className="text-lg font-semibold text-white">
            AI Assessment History
          </h2>
          <p className="mt-1 text-sm text-slate-400">
            Historical machine condition assessments
          </p>
        </div>

        <span className="rounded-lg bg-cyan-500/10 px-3 py-2 text-sm text-cyan-400">
          {assessments.length} Records
        </span>
      </div>

      {assessments.length === 0 ? (
        <p className="py-6 text-slate-400">
          No AI assessments have been recorded yet.
        </p>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full min-w-[1050px] text-left text-sm">
            <thead className="border-b border-slate-700 text-slate-400">
              <tr>
                <th className="p-3">Date</th>
                <th className="p-3">Equipment ID</th>
                <th className="p-3">Vibration</th>
                <th className="p-3">Temperature</th>
                <th className="p-3">Pressure</th>
                <th className="p-3">AI Score</th>
                <th className="p-3">Status</th>
                <th className="p-3">Model</th>
              </tr>
            </thead>

            <tbody>
              {assessments.map((item) => (
                <tr
                  key={item.id}
                  className="border-b border-slate-800 text-slate-200"
                >
                  <td className="p-3 whitespace-nowrap">
                    {new Date(item.assessmentTimestamp).toLocaleString()}
                  </td>

                  <td className="p-3 font-mono text-xs text-cyan-400">
                    {item.equipmentId.slice(0, 8)}
                  </td>

                  <td className="p-3">{item.vibration} mm/s</td>
                  <td className="p-3">{item.temperature} °C</td>
                  <td className="p-3">{item.pressure} bar</td>

                  <td className="p-3 font-mono">
                    {item.anomalyScore.toFixed(6)}
                  </td>

                  <td className="p-3">
                    <span
                      className={
                        item.isAnomaly
                          ? 'rounded bg-red-500/20 px-2 py-1 text-red-400'
                          : 'rounded bg-emerald-500/20 px-2 py-1 text-emerald-400'
                      }
                    >
                      {item.isAnomaly ? 'Anomaly' : 'Normal'}
                    </span>
                  </td>

                  <td className="p-3 whitespace-nowrap">
                    {item.modelName}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className="mt-5 space-y-3">
            {assessments.map((item) => (
              <details
                key={`explanation-${item.id}`}
                className="rounded-lg border border-slate-700 p-4"
              >
                <summary className="cursor-pointer text-sm font-medium text-cyan-400">
                  View AI explanation — {item.equipmentId.slice(0, 8)}
                </summary>

                <p className="mt-3 text-sm leading-6 text-slate-300">
                  {item.explanation}
                </p>
              </details>
            ))}
          </div>
        </div>
      )}

      <p className="mt-4 text-xs text-slate-500">
        AI scores are model outputs and should be interpreted using
        the model's documented scoring convention.
      </p>
    </section>
  )
}
