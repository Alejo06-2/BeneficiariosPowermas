import { useQuery } from '@tanstack/react-query'

export function EstadoApi() {
  const { isPending, isError } = useQuery({
    queryKey: ['estado-api'],
    queryFn: async ({ signal }) => {
      const respuesta = await fetch('/api/health', { signal })

      if (!respuesta.ok || (await respuesta.text()) !== 'Healthy') {
        throw new Error('Servicio no disponible')
      }

      return true
    },
    retry: false,
  })

  let mensaje = 'Servicio conectado'

  if (isPending) {
    mensaje = 'Comprobando conexión con el servicio…'
  } else if (isError) {
    mensaje = 'Servicio no disponible'
  }

  return (
    <p role="status" className="mt-4 text-sm text-slate-600">
      {mensaje}
    </p>
  )
}
