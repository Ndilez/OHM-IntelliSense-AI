
import { useEffect, useState } from 'react'
import { getEquipmentAssessments } from '../services/api'
import type { Equipment } from '../types/equipment'
import type { AnomalyAssessment } from '../types/assessment'

export function useAssessments(equipment: Equipment[]) {
  const [assessments, setAssessments] = useState<AnomalyAssessment[]>([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [refreshKey, setRefreshKey] = useState(0)

  useEffect(() => {
    let active = true

    async function loadAssessments() {
      if (equipment.length === 0) {
        setAssessments([])
        setLoading(false)
        return
      }

      setLoading(true)
      setError(null)

      try {
        const results = await Promise.all(
          equipment.map(item => getEquipmentAssessments(item.id))
        )

        if (active) {
          setAssessments(results.flat())
        }
      } catch (err) {
        if (active) {
          setError(
            err instanceof Error
              ? err.message
              : 'Unable to retrieve AI assessments.'
          )
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    loadAssessments()

    return () => {
      active = false
    }
  }, [equipment, refreshKey])

  const refreshAssessments = () => {
    setRefreshKey(current => current + 1)
  }

  const totalAssessments = assessments.length

  const warningCount = assessments.filter(
    assessment => assessment.isAnomaly
  ).length

  return {
    assessments,
    loading,
    error,
    totalAssessments,
    warningCount,
    refreshAssessments,
  }
}
