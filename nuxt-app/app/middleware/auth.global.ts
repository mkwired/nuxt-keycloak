export default defineNuxtRouteMiddleware((to) => {
  const { loggedIn, user } = useUserSession()
  
  // Allow access to login and auth callback routes
  if (to.path === '/login' || to.path.startsWith('/auth/')) {
    return
  }
  
  // Allow access if page has auth: false in meta
  if (to.meta.auth === false) {
    return
  }
  
  // Redirect to login if not logged in
  if (!loggedIn.value) {
    return navigateTo('/login')
  }
})