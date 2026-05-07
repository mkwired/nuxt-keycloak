<template>
  <div>
    <div v-if="!loggedIn">
      <a href="/login" class="text-blue-500 hover:underline">
        Please log in to access the site
      </a>
    </div>
    <div v-else>
      <AuthState v-slot="{ clear }">
        <button 
          @click="clear" 
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 dark:bg-blue-700 rounded-md hover:bg-blue-700 dark:hover:bg-blue-600 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500"
        >
          Logout
        </button>
      </AuthState>
    </div>
    <NuxtPage />
  </div>
</template>

<script setup lang="ts">
const { loggedIn, user } = useUserSession()

</script>