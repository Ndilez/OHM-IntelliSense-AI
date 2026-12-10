
import {
  Boxes,
  CheckCircle2,
  AlertTriangle,
  Activity,
  BrainCircuit,
} from 'lucide-react'

import MetricCard from '../components/MetricCard'
import EquipmentStatus from '../components/EquipmentStatus'
import SensorMonitoring from '../components/SensorMonitoring'
import AssessmentHistory from '../components/AssessmentHistory'
import { useEquipment } from '../hooks/useEquipment'
import { useAssessments } from '../hooks/useAssessments'
import RunAnalysis from '../components/RunAnalysis'



export default function Dashboard() {
  const {
    equipment,
    loading,
    error,
    totalEquipment,
    operationalEquipment,
  } = useEquipment()

  const {
  assessments,
  loading: assessmentsLoading,
  error: assessmentsError,
  totalAssessments,
  warningCount,
  refreshAssessments,
} = useAssessments(equipment)

  

  const operationalPercentage =
    totalEquipment > 0
      ? Math.round((operationalEquipment / totalEquipment) * 100)
      : 0

  return (
    <main className="min-w-0 flex-1 space-y-6 p-6 lg:p-8">
      {/* Dashboard introduction */}
      <section className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold text-white">
            Operational Overview
          </h2>
          <p className="mt-2 text-sm text-slate-400">
            Monitor industrial equipment and machine health.
          </p>
        </div>

        <div className="flex items-center gap-2 rounded-lg border border-emerald-500/20 bg-emerald-500/10 px-3 py-2">
          <span className="h-2 w-2 rounded-full bg-emerald-400" />
          <span className="text-xs font-medium text-emerald-400">
            Database Connected
          </span>
        </div>
      </section>

      {/* Key performance indicators */}
      <section className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard
          title="Total Equipment"
          value={loading ? '...' : error ? '—' : String(totalEquipment)}
          description="Registered equipment"
          icon={Boxes}
          accent="cyan"
        />

        <MetricCard
          title="Operational"
          value={loading ? '...' : error ? '—' : String(operationalEquipment)}
          description={`${operationalPercentage}% of registered equipment`}
          icon={CheckCircle2}
          accent="emerald"
          trend={`${operationalPercentage}%`}
          trendDirection="neutral"
        />

        <MetricCard
  title="Warnings"
  value={assessmentsLoading ? '...' : assessmentsError ? '—' : String(warningCount)}
  description="AI-detected anomalies"
  icon={AlertTriangle}
  accent="amber"
/>

        <MetricCard
  title="AI Assessments"
  value={assessmentsLoading ? '...' : assessmentsError ? '—' : String(totalAssessments)}
  description="Saved assessment records"
  icon={BrainCircuit}
  accent="rose"
/>

</section>

      {/* Equipment and sensor monitoring */}
      <section className="grid grid-cols-1 gap-6 xl:grid-cols-2">

        <EquipmentStatus
          equipment={equipment}
          loading={loading}
          error={error}
        />

        <SensorMonitoring />
      </section>
{equipment.length > 0 && (
  <RunAnalysis
    equipmentId={equipment[0].id}
    onAnalysisComplete={refreshAssessments}
  />
)}

      <AssessmentHistory
  assessments={assessments}
  loading={assessmentsLoading}
  error={assessmentsError}
/>

      {/* AI information */}
      <section className="rounded-xl border border-cyan-500/20 bg-gradient-to-r from-cyan-500/10 to-slate-900 p-6">
        <div className="flex items-start gap-4">
          <div className="rounded-xl bg-cyan-500/10 p-3 text-cyan-400">
            <Activity size={24} />
          </div>

          <div>
            <h3 className="font-semibold text-white">
              AI Condition Monitoring
            </h3>

            <p className="mt-2 max-w-3xl text-sm leading-6 text-slate-400">
              OHM IntelliSense AI uses an Isolation Forest model to
              identify unusual patterns in vibration, temperature
              and pressure measurements.
            </p>

            <p className="mt-3 text-xs text-amber-400">
              Current model uses synthetic training data and requires
              validation against real industrial measurements.
            </p>
          </div>
        </div>
      </section>
    </main>
  )
}
