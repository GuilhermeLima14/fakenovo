import { expect, test } from 'vitest'
import { render } from 'vitest-browser-react'
import App from '../src/App.tsx'
import { userEvent } from 'vitest/browser'

test('test counter button', async () => {
  const { getByText } = await render(<App />)
  
  for (let i = 0; i < 10; i++) {
    let btn = getByText(`count is ${i}`)
    await userEvent.click(btn)
    await expect.element(getByText(`count is ${i+1}`)).toBeInTheDocument()
  }
})
