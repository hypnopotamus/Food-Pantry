import { useState } from 'react'
import { Box, Button, Typography, Container, Stack, Link } from '@mui/material'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'

function App() {
  const [count, setCount] = useState(0)

  return (
    <Container>
      <Box
        sx={{
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          justifyContent: 'center',
          minHeight: '100vh',
          textAlign: 'center',
        }}
      >
        <Stack direction="row">
          <Link href="https://vite.dev" target="_blank" rel="noopener noreferrer">
            <Box
              component="img"
              src={viteLogo}
              alt="Vite logo"
              sx={{ height: '6em', padding: '1.5em' }}
            />
          </Link>
          <Link href="https://react.dev" target="_blank" rel="noopener noreferrer">
            <Box
              component="img"
              src={reactLogo}
              alt="React logo"
              sx={{ height: '6em', padding: '1.5em' }}
            />
          </Link>
        </Stack>

        <Typography variant="h2" gutterBottom>
          Vite + React
        </Typography>

        <Box>
          <Button
            variant="contained"
            size="large"
            onClick={() => setCount((count) => count + 1)}
            sx={{ mb: 2 }}
          >
            count is {count}
          </Button>
          <Typography>
            Edit <code>src/App.tsx</code> and save to test HMR
          </Typography>
        </Box>

        <Typography variant="body2" color="text.secondary">
          Click on the Vite and React logos to learn more
        </Typography>
      </Box>
    </Container>
  )
}

export default App
