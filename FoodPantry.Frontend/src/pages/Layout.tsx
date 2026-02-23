import { AppBar, Container, Divider, Drawer, IconButton, List, ListItem, ListItemButton, ListItemIcon, ListItemText, Toolbar, Typography, useTheme } from '@mui/material';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { useState } from 'react';
import MenuIcon from '@mui/icons-material/Menu';
import ListIcon from '@mui/icons-material/List';
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft';

export const Layout = () => {
  const theme = useTheme();
  const [open, setOpen] = useState(false);

  return (
    <>
      <Drawer
        variant="temporary"
        anchor="left"
        open={open}
        onClose={() => setOpen(false)}
      >
        <List>
          <ListItemButton onClick={() => setOpen(false)}>
            <ListItemIcon>
              <ChevronLeftIcon />
            </ListItemIcon>
          </ListItemButton>
          <Divider />
          <NavigationListItem route="/list" name="List" />
          <NavigationListItem route="/needed" name="Needed Items" />
        </List>
      </Drawer>
      <AppBar position="sticky">
        <Toolbar>
          <IconButton
            onClick={() => setOpen(true)}
            edge="start"
          >
            <MenuIcon />
          </IconButton>
          <Container>
            <Typography variant="h6" noWrap>
              Shopping List
            </Typography>
          </Container>
        </Toolbar>
      </AppBar>
      <main style={{ padding: theme.spacing(1) }}>
        <Outlet />
      </main>
    </>
  )
};

const NavigationListItem = ({ route, name }: { route: string, name: string }) => {
  const navigate = useNavigate();
  const location = useLocation();

  return (
    <ListItem>
      <ListItemButton onClick={() => navigate(route)} selected={location.pathname === route}>
        <ListItemIcon>
          <ListIcon />
        </ListItemIcon>
        <ListItemText primary={name} />
      </ListItemButton>
    </ListItem>
  );
}