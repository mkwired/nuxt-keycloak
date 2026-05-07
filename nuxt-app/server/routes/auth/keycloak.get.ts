export default defineOAuthKeycloakEventHandler({
  config: {
    authorizationParams: {
      prompt: 'login'
    }
  },
  async onSuccess(event, { user, tokens }) {
    await setUserSession(event, {
      user: {
        keycloakId: user.id,
        user
      }
    })
    return sendRedirect(event, '/')
  },
  // Optional, will return a json error and 401 status code by default
  onError(event, error) {
    console.error('KeyCloak OAuth error:', error)
    return sendRedirect(event, '/')
  },
})
