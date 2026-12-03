import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BeneficiariosPage } from '../features/beneficiarios/BeneficiariosPage'

const queryClient = new QueryClient()

export function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BeneficiariosPage />
    </QueryClientProvider>
  )
}
