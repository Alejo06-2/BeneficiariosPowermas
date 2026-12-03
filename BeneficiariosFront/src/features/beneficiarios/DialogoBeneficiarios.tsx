import { useEffect, useRef, type ReactNode } from 'react'

interface Props {
  tituloId: string
  descripcionId?: string
  ocupado: boolean
  cerrar: () => void
  children: ReactNode
}

export function DialogoBeneficiarios({ tituloId, descripcionId, ocupado, cerrar, children }: Props) {
  const dialogo = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const elemento = dialogo.current
    elemento?.showModal()
    return () => elemento?.close()
  }, [])

  return (
    <dialog ref={dialogo} className="dialogo" aria-labelledby={tituloId} aria-describedby={descripcionId}
      onCancel={(event) => {
        event.preventDefault()
        if (!ocupado) cerrar()
      }}>
      {children}
    </dialog>
  )
}
