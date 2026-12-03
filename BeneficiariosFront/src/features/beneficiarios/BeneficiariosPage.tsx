import { EstadoApi } from '../../shared/api/EstadoApi'

export function BeneficiariosPage() {
  return (
    <main className="mx-auto max-w-5xl px-6 py-12">
      <h1 className="text-3xl font-semibold tracking-tight">Gestión de Beneficiarios</h1>
      <EstadoApi />
    </main>
  )
}
