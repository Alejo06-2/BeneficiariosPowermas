import { useState, type FormEvent } from 'react'
import { DialogoBeneficiarios } from './DialogoBeneficiarios'
import { ErrorApi, type Beneficiario, type DatosBeneficiario, type DocumentoIdentidad } from './beneficiariosApi'

type Campos = Record<keyof DatosBeneficiario, string>
type Errores = Partial<Campos>

interface Props {
  beneficiario?: Beneficiario
  documentos: DocumentoIdentidad[]
  guardando: boolean
  cerrar: () => void
  guardar: (datos: DatosBeneficiario) => Promise<void>
}

const camposVacios: Campos = {
  nombres: '', apellidos: '', documentoIdentidadId: '', numeroDocumento: '', fechaNacimiento: '', sexo: '',
}

function fechaLocal() {
  const fecha = new Date()
  return `${fecha.getFullYear()}-${String(fecha.getMonth() + 1).padStart(2, '0')}-${String(fecha.getDate()).padStart(2, '0')}`
}

export function BeneficiarioFormulario({ beneficiario, documentos, guardando, cerrar, guardar }: Props) {
  const [campos, setCampos] = useState<Campos>(
    beneficiario ? {
      nombres: beneficiario.nombres,
      apellidos: beneficiario.apellidos,
      documentoIdentidadId: String(beneficiario.documentoIdentidadId),
      numeroDocumento: beneficiario.numeroDocumento,
      fechaNacimiento: beneficiario.fechaNacimiento,
      sexo: beneficiario.sexo,
    } : camposVacios,
  )
  const [errores, setErrores] = useState<Errores>({})
  const [errorGeneral, setErrorGeneral] = useState('')
  const documento = documentos.find(({ id }) => String(id) === campos.documentoIdentidadId)
  const hoy = fechaLocal()

  function cambiar(campo: keyof Campos, valor: string) {
    setCampos((actual) => ({ ...actual, [campo]: valor }))
    setErrores((actual) => ({ ...actual, [campo]: undefined,
      ...(campo === 'documentoIdentidadId' ? { numeroDocumento: undefined } : {}) }))
    setErrorGeneral('')
  }

  async function enviar(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (guardando) return

    const datos = {
      ...campos,
      nombres: campos.nombres.trim(),
      apellidos: campos.apellidos.trim(),
      numeroDocumento: campos.numeroDocumento.trim(),
      documentoIdentidadId: Number(campos.documentoIdentidadId),
    }
    const erroresLocales: Errores = {}
    if (!datos.nombres) erroresLocales.nombres = 'Ingresa los nombres.'
    if (!datos.apellidos) erroresLocales.apellidos = 'Ingresa los apellidos.'
    if (!documento) erroresLocales.documentoIdentidadId = 'Selecciona un tipo de documento activo.'
    if (!datos.numeroDocumento) {
      erroresLocales.numeroDocumento = 'Ingresa el número de documento.'
    } else if (documento && (datos.numeroDocumento.length !== documento.longitud ||
      (documento.soloNumeros && !/^[0-9]+$/.test(datos.numeroDocumento)))) {
      erroresLocales.numeroDocumento = `Ingresa ${documento.longitud} ${documento.soloNumeros ? 'dígitos' : 'caracteres'}.`
    }
    if (!datos.fechaNacimiento) erroresLocales.fechaNacimiento = 'Ingresa la fecha de nacimiento.'
    else if (datos.fechaNacimiento > hoy) erroresLocales.fechaNacimiento = 'La fecha no puede ser futura.'
    if (!datos.sexo) erroresLocales.sexo = 'Selecciona el sexo.'

    setErrores(erroresLocales)
    setErrorGeneral('')
    const primerError = Object.keys(erroresLocales)[0]
    if (primerError) {
      const control = event.currentTarget.elements.namedItem(primerError)
      if (control instanceof HTMLElement) control.focus()
      return
    }

    try {
      await guardar(datos)
    } catch (error) {
      setErrorGeneral(error instanceof ErrorApi ? error.message : 'No se pudo conectar con la API.')
      if (error instanceof ErrorApi) {
        setErrores(Object.fromEntries(Object.entries(error.campos).map(([campo, mensajes]) => [campo, mensajes[0]])))
      }
    }
  }

  function atributos(campo: keyof Campos) {
    return {
      name: campo,
      value: campos[campo],
      required: true,
      'aria-invalid': Boolean(errores[campo]),
      'aria-describedby': errores[campo] ? `${campo}-error` : undefined,
    }
  }

  function mensaje(campo: keyof Campos) {
    return errores[campo] && <span className="error-campo" id={`${campo}-error`}>{errores[campo]}</span>
  }

  return (
    <DialogoBeneficiarios tituloId="titulo-formulario" ocupado={guardando} cerrar={cerrar}>
      <form noValidate onSubmit={enviar}>
        <div className="dialogo-titulo">
          <h2 id="titulo-formulario">{beneficiario ? 'Editar beneficiario' : 'Nuevo beneficiario'}</h2>
          <button className="boton-icono" type="button" disabled={guardando} onClick={cerrar} aria-label="Cerrar formulario">×</button>
        </div>
        <fieldset disabled={guardando} className="formulario-campos">
          <label>Nombres
            <input {...atributos('nombres')} maxLength={100} onChange={(e) => cambiar('nombres', e.target.value)} />
            {mensaje('nombres')}
          </label>
          <label>Apellidos
            <input {...atributos('apellidos')} maxLength={100} onChange={(e) => cambiar('apellidos', e.target.value)} />
            {mensaje('apellidos')}
          </label>
          <label>Tipo de documento
            <select {...atributos('documentoIdentidadId')} onChange={(e) => cambiar('documentoIdentidadId', e.target.value)}>
              <option value="">Selecciona un tipo</option>
              {documentos.map((item) => <option key={item.id} value={item.id}>{item.abreviatura} · {item.pais}</option>)}
            </select>
            {mensaje('documentoIdentidadId')}
          </label>
          <label>Número de documento
            <input {...atributos('numeroDocumento')} maxLength={20} inputMode={documento?.soloNumeros ? 'numeric' : 'text'}
              aria-describedby={errores.numeroDocumento ? 'numeroDocumento-error' : documento ? 'formato-documento' : undefined}
              onChange={(e) => cambiar('numeroDocumento', e.target.value)} />
            {mensaje('numeroDocumento') || (documento && <span id="formato-documento" className="ayuda-campo">
              {documento.longitud} {documento.soloNumeros ? 'dígitos' : 'caracteres'}
            </span>)}
          </label>
          <label>Fecha de nacimiento
            <input {...atributos('fechaNacimiento')} type="date" max={hoy} onChange={(e) => cambiar('fechaNacimiento', e.target.value)} />
            {mensaje('fechaNacimiento')}
          </label>
          <label>Sexo
            <select {...atributos('sexo')} onChange={(e) => cambiar('sexo', e.target.value)}>
              <option value="">Selecciona una opción</option>
              <option value="F">Femenino</option>
              <option value="M">Masculino</option>
            </select>
            {mensaje('sexo')}
          </label>
        </fieldset>
        {errorGeneral && <p className="aviso-error mx-6 mb-4" role="alert">{errorGeneral}</p>}
        <div className="dialogo-acciones">
          <button className="boton-secundario" type="button" disabled={guardando} onClick={cerrar}>Cancelar</button>
          <button className="boton-primario" type="submit" disabled={guardando}>{guardando ? 'Guardando…' : 'Guardar beneficiario'}</button>
        </div>
      </form>
    </DialogoBeneficiarios>
  )
}
