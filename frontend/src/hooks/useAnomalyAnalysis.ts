
import { useState } from 'react'
import { runAnomalyAnalysis } from '../services/api'

interface AnalysisResult {
  equipmentId: string
  assessmentsSaved: number
  message: string
}

export function useAnomalyAnalysis() {
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [result, setResult] = useState<AnalysisResult | null>(null)

  async function runAnalysis(
    equipmentId: string,
    startTime: string,
    endTime: string
  ) {
    setLoading(true)
    setError(null)
    setResult(null)

    try {
      const response = await runAnomalyAnalysis(
        equipmentId,
        startTime,
        endTime,
        10
      )

      setResult(response)
      return response
    } catch (err) {
      const message =
        err instanceof Error
          ? err.message
          : 'Unable to complete AI analysis.'

      setError(message)
      throw err
    } finally {
      setLoading(false)
    }
  }

  return {
    runAnalysis,
    loading,
    error,
    result,
  }
}
