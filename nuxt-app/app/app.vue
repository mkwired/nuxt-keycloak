<template>
  <div class="min-h-screen">
    <header
      v-if="loggedIn"
      class="sticky top-0 z-20 border-b border-slate-200/80 bg-white/85 backdrop-blur"
    >
      <div class="mx-auto flex max-w-6xl items-center justify-between gap-4 px-5 py-3 sm:px-6 lg:px-8">
        <NuxtLink to="/" class="flex items-center gap-3">
          <span class="grid size-9 place-items-center rounded-md bg-brand text-sm font-bold text-white shadow-sm">
            NK
          </span>
          <span>
            <span class="block text-sm font-semibold text-ink">Nuxt Keycloak</span>
            <span class="block text-xs text-muted">Authenticated workspace</span>
          </span>
        </NuxtLink>

        <div class="flex items-center gap-3">
          <span class="hidden max-w-52 truncate text-sm text-muted sm:inline">
            {{ displayName }}
          </span>
          <button
            class="rounded-md border border-slate-300 bg-white px-3 py-2 text-sm font-medium text-slate-700 shadow-sm hover:border-slate-400 hover:bg-slate-50 focus:outline-none focus:ring-2 focus:ring-brand/30"
            type="button"
            @click="handleSignOut"
          >
            Sign out
          </button>
        </div>
      </div>
    </header>

    <NuxtPage />
  </div>
</template>

<script setup lang="ts">
const { loggedIn, user, clear } = useUserSession()

const displayName = computed(() => {
  const sessionUser = user.value as Record<string, unknown> | null
  return String(
    sessionUser?.name ||
      sessionUser?.preferred_username ||
      sessionUser?.email ||
      sessionUser?.keycloakId ||
      'Signed in'
  )
})

const handleSignOut = async () => {
  await clear()
  await navigateTo('/login', { replace: true })
}
</script>
