
import { useEffect, useState } from 'react'
import { getEquipment } from '../services/api'
import type { Equipment } from '../types/equipment'

export function useEquipment() {
  const [equipment, setEquipment] = useState<Equipment[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let active = true

    async function loadEquipment() {
      try {
        const data = await getEquipment()

        if (active) {
          setEquipment(data)
          setError(null)
        }
      } catch (err) {
        if (active) {
          setError(
            err instanceof Error
              ? err.message
              : 'Unable to retrieve equipment.'
          )
        }
      } finally {
        if (active) {
          setLoading(false)
        }
      }
    }

    loadEquipment()

    return () => {
      active = false
    }
  }, [])

  const totalEquipment = equipment.length

  const operationalEquipment = equipment.filter(
    item => item.isOperational
  ).length

  return {
    equipment,
    loading,
    error,
    totalEquipment,
    operationalEquipment,
  }
}
