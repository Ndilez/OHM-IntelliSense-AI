
import type { Equipment } from '../types/equipment'
import type { AnomalyAssessment } from '../types/assessment'

const API_BASE_URL = 'http://localhost:5089/api'

export async function getEquipment(): Promise<Equipment[]> {
  const response = await fetch(`${API_BASE_URL}/Equipment`)

  if (!response.ok) {
    throw new Error(`Failed to retrieve equipment: HTTP ${response.status}`)
  }

  return response.json() as Promise<Equipment[]>
}

export async function getEquipmentAssessments(
  equipmentId: string
): Promise<AnomalyAssessment[]> {
  const response = await fetch(
    `${API_BASE_URL}/AnomalyAnalysis/equipment/${equipmentId}/assessments`
  )

  if (!response.ok) {
    throw new Error(
      `Failed to retrieve AI assessments: HTTP ${response.status}`
    )
  }

  return response.json() as Promise<AnomalyAssessment[]>
}


export async function runAnomalyAnalysis(
  equipmentId: string,
  startTime: string,
  endTime: string,
  toleranceSeconds: number = 10
): Promise<{ equipmentId: string; assessmentsSaved: number; message: string }> {
  const params = new URLSearchParams({
    startTime,
    endTime,
    toleranceSeconds: String(toleranceSeconds),
  })

  const response = await fetch(
    `${API_BASE_URL}/AnomalyAnalysis/equipment/${equipmentId}/run?${params}`,
    {
      method: 'POST',
      headers: {
        Accept: 'application/json',
      },
    }
  )

  if (!response.ok) {
    const errorMessage = await response.text()
    throw new Error(
      errorMessage || `AI analysis failed: HTTP ${response.status}`
    )
  }

  return response.json()
}

