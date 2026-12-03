import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { BeneficiarioFormulario } from './BeneficiarioFormulario'
import { DialogoBeneficiarios } from './DialogoBeneficiarios'
import {
  eliminarBeneficiario, ErrorApi, guardarBeneficiario, listarBeneficiarios, listarDocumentos,
  type Beneficiario, type DatosBeneficiario,
} from './beneficiariosApi'

const claveBeneficiarios = ['beneficiarios']
const formatoFecha = new Intl.DateTimeFormat('es-PE', { timeZone: 'UTC', dateStyle: 'medium' })

export function BeneficiariosPage() {
  const cliente = useQueryClient()
  const [formulario, setFormulario] = useState<{ beneficiario?: Beneficiario } | null>(null)
  const [porEliminar, setPorEliminar] = useState<Beneficiario | null>(null)
  const [aviso, setAviso] = useState('')
  const consulta = useQuery({
    queryKey: claveBeneficiarios,
    queryFn: ({ signal }) => listarBeneficiarios(signal),
    retry: false,
  })
  const catalogo = useQuery({
    queryKey: ['documentos-identidad'],
    queryFn: ({ signal }) => listarDocumentos(signal),
    retry: false,
  })
  const guardar = useMutation({
    mutationFn: ({ datos, id }: { datos: DatosBeneficiario; id?: number }) => guardarBeneficiario(datos, id),
    onSuccess: async (_, { id }) => {
      await cliente.invalidateQueries({ queryKey: claveBeneficiarios })
      setAviso(id === undefined ? 'Beneficiario registrado.' : 'Cambios guardados.')
      setFormulario(null)
    },
  })
  const eliminar = useMutation({
    mutationFn: eliminarBeneficiario,
    onSuccess: async () => {
      await cliente.invalidateQueries({ queryKey: claveBeneficiarios })
      setAviso('Beneficiario eliminado.')
      setPorEliminar(null)
    },
  })
  const documentos = catalogo.data ?? []
  const puedeGuardar = documentos.length > 0
  const beneficiarios = consulta.data ?? []

  function abrirFormulario(beneficiario?: Beneficiario) {
    setAviso('')
    eliminar.reset()
    setFormulario({ beneficiario })
  }

  function abrirConfirmacion(beneficiario: Beneficiario) {
    setAviso('')
    eliminar.reset()
    setPorEliminar(beneficiario)
  }

  return (
    <>
      <header className="encabezado">
        <div className="contenedor flex flex-wrap items-center justify-between gap-6">
          <h1>Gestión de beneficiarios</h1>
          <button className="boton-primario" disabled={!puedeGuardar} onClick={() => abrirFormulario()}>
            <span aria-hidden="true">+</span> Nuevo beneficiario
          </button>
        </div>
      </header>
      <main className="contenedor contenido">
        {catalogo.isError && <div className="aviso-error" role="alert">
          No se pudo cargar el catálogo de documentos. <button className="enlace" onClick={() => void catalogo.refetch()}>Reintentar</button>
        </div>}
        {catalogo.isSuccess && !puedeGuardar && <p className="aviso-error" role="status">No hay tipos de documento activos para registrar beneficiarios.</p>}
        {aviso && <p className="aviso-exito" role="status">{aviso}</p>}

        <section className="panel" aria-labelledby="titulo-listado">
          <div className="panel-titulo">
            <h2 id="titulo-listado">Beneficiarios registrados</h2>
            {consulta.isSuccess && <span className="contador">{beneficiarios.length} {beneficiarios.length === 1 ? 'registro' : 'registros'}</span>}
          </div>
          {consulta.isPending && <p className="estado-listado" role="status">Cargando beneficiarios…</p>}
          {consulta.isError && <div className="estado-listado" role="alert">
            <p>No se pudo cargar el listado.</p>
            <button className="boton-secundario" onClick={() => void consulta.refetch()}>Reintentar</button>
          </div>}
          {consulta.isSuccess && (beneficiarios.length === 0
            ? <p className="estado-listado">Todavía no hay beneficiarios registrados.</p>
            : <div className="listado">
              <table role="table" aria-labelledby="titulo-listado">
                <thead role="rowgroup"><tr role="row">
                  <th scope="col" role="columnheader">Nombre completo</th>
                  <th scope="col" role="columnheader">Documento</th>
                  <th scope="col" role="columnheader">Fecha de nacimiento</th>
                  <th scope="col" role="columnheader">Sexo</th>
                  <th scope="col" role="columnheader">Acciones</th>
                </tr></thead>
                <tbody role="rowgroup">
                  {beneficiarios.map((beneficiario) => {
                    const documento = documentos.find(({ id }) => id === beneficiario.documentoIdentidadId)
                    const nombre = `${beneficiario.nombres} ${beneficiario.apellidos}`
                    return <tr key={beneficiario.id} role="row">
                      <th scope="row" role="rowheader">{nombre}</th>
                      <td role="cell">
                        <span className="etiqueta-movil" aria-hidden="true">Documento</span>
                        <span className="tipo-documento">{documento?.abreviatura ?? 'Documento'}</span>{' '}
                        <span className="numero-documento">{beneficiario.numeroDocumento}</span>
                      </td>
                      <td role="cell">
                        <span className="etiqueta-movil" aria-hidden="true">Nacimiento</span>
                        {formatoFecha.format(new Date(beneficiario.fechaNacimiento))}
                      </td>
                      <td role="cell"><span className="etiqueta-movil" aria-hidden="true">Sexo</span>{beneficiario.sexo === 'F' ? 'Femenino' : 'Masculino'}</td>
                      <td role="cell"><div className="acciones-fila">
                        <button className="accion-fila" aria-label={`Editar a ${nombre}`} disabled={!puedeGuardar || eliminar.isPending}
                          onClick={() => abrirFormulario(beneficiario)}>Editar</button>
                        <button className="accion-fila accion-peligro" aria-label={`Eliminar a ${nombre}`} disabled={eliminar.isPending}
                          onClick={() => abrirConfirmacion(beneficiario)}>Eliminar</button>
                      </div></td>
                    </tr>
                  })}
                </tbody>
              </table>
            </div>)}
        </section>
      </main>
      {formulario && <BeneficiarioFormulario
        beneficiario={formulario.beneficiario}
        documentos={documentos}
        guardando={guardar.isPending}
        cerrar={() => setFormulario(null)}
        guardar={(datos) => guardar.mutateAsync({ datos, id: formulario.beneficiario?.id })}
      />}
      {porEliminar && <DialogoBeneficiarios tituloId="titulo-eliminar" descripcionId="descripcion-eliminar"
        ocupado={eliminar.isPending} cerrar={() => setPorEliminar(null)}>
        <div className="dialogo-titulo">
          <h2 id="titulo-eliminar">Eliminar beneficiario</h2>
        </div>
        <p className="px-6 py-5 text-sm text-slate-700" id="descripcion-eliminar">
          Se eliminará el registro de <strong>{porEliminar.nombres} {porEliminar.apellidos}</strong>.
        </p>
        {eliminar.isError && <p className="aviso-error mx-6 mb-4" role="alert">
          {eliminar.error instanceof ErrorApi ? eliminar.error.message : 'No se pudo conectar con la API.'}
        </p>}
        <div className="dialogo-acciones">
          <button className="boton-secundario" type="button" disabled={eliminar.isPending} onClick={() => setPorEliminar(null)}>Cancelar</button>
          <button className="boton-peligro" type="button" disabled={eliminar.isPending} onClick={() => eliminar.mutate(porEliminar.id)}>
            {eliminar.isPending ? 'Eliminando…' : 'Eliminar beneficiario'}
          </button>
        </div>
      </DialogoBeneficiarios>}
    </>
  )
}
