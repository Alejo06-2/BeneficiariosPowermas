export interface DocumentoIdentidad {
  id: number
  nombre: string
  abreviatura: string
  pais: string
  longitud: number
  soloNumeros: boolean
}

export interface DatosBeneficiario {
  nombres: string
  apellidos: string
  documentoIdentidadId: number
  numeroDocumento: string
  fechaNacimiento: string
  sexo: string
}

export interface Beneficiario extends DatosBeneficiario {
  id: number
}

export class ErrorApi extends Error {
  constructor(mensaje: string, readonly campos: Record<string, string[]> = {}) {
    super(mensaje)
  }
}

async function solicitar(ruta: string, opciones?: RequestInit): Promise<Response> {
  const headers = new Headers(opciones?.headers)
  headers.set('Accept', 'application/json, application/problem+json')
  if (opciones?.body) headers.set('Content-Type', 'application/json')

  const respuesta = await fetch(`/api/${ruta}`, { ...opciones, headers })
  if (respuesta.ok) return respuesta

  const problema = await respuesta.json().catch(() => null) as {
    detail?: string
    errors?: Record<string, string[]>
  } | null

  if (respuesta.status === 400) {
    throw new ErrorApi('Revisa los datos del formulario.', problema?.errors)
  }
  if (respuesta.status === 409) {
    throw new ErrorApi(problema?.detail || 'Ya existe un beneficiario con ese documento.')
  }
  if (respuesta.status === 404) {
    throw new ErrorApi('El registro ya no está disponible. Actualiza el listado.')
  }

  throw new ErrorApi('No se pudo completar la operación. Intenta nuevamente.')
}

export async function listarBeneficiarios(
  limite: number, antesDeId: number | null, signal: AbortSignal,
): Promise<Beneficiario[]> {
  const parametros = new URLSearchParams({ limite: String(limite) })
  if (antesDeId !== null) parametros.set('antesDeId', String(antesDeId))

  return (await solicitar(`beneficiarios?${parametros}`, { signal })).json()
}

export async function listarDocumentos(signal: AbortSignal): Promise<DocumentoIdentidad[]> {
  return (await solicitar('documentos-identidad', { signal })).json()
}

export async function guardarBeneficiario(datos: DatosBeneficiario, id?: number): Promise<void> {
  const ruta = id === undefined ? 'beneficiarios' : `beneficiarios/${id}`
  await solicitar(ruta, { method: id === undefined ? 'POST' : 'PUT', body: JSON.stringify(datos) })
}

export async function eliminarBeneficiario(id: number): Promise<void> {
  await solicitar(`beneficiarios/${id}`, { method: 'DELETE' })
}
