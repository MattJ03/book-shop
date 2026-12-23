import { ref, reactive, computed } from 'vue';
import { defineStore } from 'pinia';

export const useAuthStore = defineStore('users', () =>  {
    const loading = ref(false);
    const error = ref(null);
    const user = ref(null);

    async function registerUser() {
         loading.value = true;
         try {
            
         }
    }
  
    return {
    loading,
    error,
    user
    }
  
});