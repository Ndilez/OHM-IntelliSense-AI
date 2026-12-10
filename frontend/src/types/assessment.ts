
export interface AnomalyAssessment {
  id: string
  equipmentId: string
  assessmentTimestamp: string
  vibration: number
  temperature: number
  pressure: number
  anomalyScore: number
  isAnomaly: boolean
  status: number
  modelName: string
  explanation: string
}
